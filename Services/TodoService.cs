using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;
using TodoApp.ViewModels;

namespace TodoApp.Services
{
    public class TodoService : ITodoService
    {
        private readonly ApplicationDbContext _context;
        private readonly GamificationService _gamification;

        public TodoService(ApplicationDbContext context, GamificationService gamification)
        {
            _context = context;
            _gamification = gamification;
        }

        public async Task<TodoIndexViewModel> GetDashboardAsync(string userId, int? listId, TaskCategory? category, string? status, string? sortBy)
        {
            var lists = await _context.TodoLists
                .Where(l => l.UserId == userId)
                .ToListAsync();

            if (!lists.Any())
            {
                var defaultList = new TodoList { Title = "Основний список", UserId = userId };
                _context.TodoLists.Add(defaultList);
                await _context.SaveChangesAsync();
                lists.Add(defaultList);
            }

            var query = _context.TodoTasks
                .Include(t => t.TodoList)
                .Include(t => t.SubTasks)
                .Where(t => t.UserId == userId && !t.IsArchived);

            if (listId.HasValue)
                query = query.Where(t => t.TodoListId == listId.Value);

            if (category.HasValue)
                query = query.Where(t => t.Category == category.Value);

            if (status == "active")
                query = query.Where(t => !t.IsCompleted);
            else if (status == "completed")
                query = query.Where(t => t.IsCompleted);

            query = sortBy switch
            {
                "priority_desc" => query.OrderByDescending(t => t.Priority).ThenBy(t => t.DueDate),
                "priority_asc" => query.OrderBy(t => t.Priority).ThenBy(t => t.DueDate),
                "date_asc" => query.OrderBy(t => t.DueDate == null).ThenBy(t => t.DueDate),
                "date_desc" => query.OrderByDescending(t => t.DueDate),
                _ => query.OrderBy(t => t.IsCompleted).ThenByDescending(t => t.CreatedAt)
            };

            return new TodoIndexViewModel
            {
                Lists = lists,
                Tasks = await query.ToListAsync(),
                Stats = await _gamification.GetOrCreateStatsAsync(userId),
                SelectedListId = listId,
                SelectedCategory = category,
                SelectedStatus = status,
                SelectedSort = sortBy
            };
        }

        public async Task<List<TodoTask>> GetTodayTasksAsync(string userId)
        {
            var endOfToday = DateTime.Today.AddDays(1).AddTicks(-1);
            return await _context.TodoTasks
                .Include(t => t.TodoList)
                .Include(t => t.SubTasks)
                .Where(t => t.UserId == userId && !t.IsArchived && !t.IsCompleted && t.DueDate != null && t.DueDate <= endOfToday)
                .OrderBy(t => t.DueDate)
                .ToListAsync();
        }

        public async Task<List<TodoTask>> GetHistoryTasksAsync(string userId)
        {
            return await _context.TodoTasks
                .Include(t => t.TodoList)
                .Where(t => t.UserId == userId && (t.IsCompleted || t.IsArchived))
                .OrderByDescending(t => t.CompletedAt ?? t.CreatedAt)
                .ToListAsync();
        }

        public async Task<TodoTask?> GetTaskByIdAsync(int id, string userId)
        {
            return await _context.TodoTasks
                .Include(t => t.SubTasks)
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        }

        public async Task CreateListAsync(string title, string userId)
        {
            if (string.IsNullOrWhiteSpace(title)) return;
            _context.TodoLists.Add(new TodoList { Title = title.Trim(), UserId = userId });
            await _context.SaveChangesAsync();
        }

        public async Task DeleteListAsync(int id, string userId)
        {
            var list = await _context.TodoLists.FirstOrDefaultAsync(l => l.Id == id && l.UserId == userId);
            if (list == null) return;
            _context.TodoLists.Remove(list);
            await _context.SaveChangesAsync();
        }

        public async Task CreateTaskAsync(TodoTask task, string userId)
        {
            var listExists = await _context.TodoLists.AnyAsync(l => l.Id == task.TodoListId && l.UserId == userId);
            if (!listExists || string.IsNullOrWhiteSpace(task.Title)) return;

            task.UserId = userId;
            task.CreatedAt = DateTime.Now;
            _context.TodoTasks.Add(task);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTaskAsync(TodoTask updated, string userId)
        {
            var existing = await _context.TodoTasks.FirstOrDefaultAsync(t => t.Id == updated.Id && t.UserId == userId);
            if (existing == null) return;

            existing.Title = updated.Title;
            existing.Description = updated.Description;
            existing.DueDate = updated.DueDate;
            existing.Priority = updated.Priority;
            existing.Category = updated.Category;
            existing.Recurrence = updated.Recurrence;
            existing.TodoListId = updated.TodoListId;

            await _context.SaveChangesAsync();
        }

        public async Task ToggleCompleteAsync(int id, string userId)
        {
            var task = await _context.TodoTasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (task == null) return;

            task.IsCompleted = !task.IsCompleted;
            task.CompletedAt = task.IsCompleted ? DateTime.Now : null;

            if (task.IsCompleted)
            {
                await _gamification.AwardTaskCompletionAsync(userId, task.Priority);

                if (task.Recurrence != RecurrenceType.None)
                {
                    var nextDate = (task.DueDate ?? DateTime.Now).AddDays(task.Recurrence == RecurrenceType.Daily ? 1 : 7);
                    _context.TodoTasks.Add(new TodoTask
                    {
                        Title = task.Title,
                        Description = task.Description,
                        Priority = task.Priority,
                        Category = task.Category,
                        Recurrence = task.Recurrence,
                        DueDate = nextDate,
                        TodoListId = task.TodoListId,
                        UserId = userId,
                        CreatedAt = DateTime.Now
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task ArchiveTaskAsync(int id, string userId)
        {
            var task = await _context.TodoTasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (task == null) return;

            task.IsArchived = true;
            task.IsCompleted = true;
            task.CompletedAt ??= DateTime.Now;
            await _context.SaveChangesAsync();
        }

        public async Task RestoreTaskAsync(int id, string userId)
        {
            var task = await _context.TodoTasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (task == null) return;

            task.IsArchived = false;
            task.IsCompleted = false;
            task.CompletedAt = null;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(int id, string userId)
        {
            var task = await _context.TodoTasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (task == null) return;

            _context.TodoTasks.Remove(task);
            await _context.SaveChangesAsync();
        }

        public async Task AddSubTaskAsync(int taskId, string title, string userId)
        {
            var task = await _context.TodoTasks.FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);
            if (task == null || string.IsNullOrWhiteSpace(title)) return;

            _context.SubTasks.Add(new SubTask { Title = title.Trim(), TodoTaskId = taskId });
            await _context.SaveChangesAsync();
        }

        public async Task ToggleSubTaskAsync(int subTaskId, string userId)
        {
            var sub = await _context.SubTasks
                .Include(s => s.TodoTask)
                .FirstOrDefaultAsync(s => s.Id == subTaskId && s.TodoTask!.UserId == userId);
            if (sub == null) return;

            sub.IsCompleted = !sub.IsCompleted;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSubTaskAsync(int subTaskId, string userId)
        {
            var sub = await _context.SubTasks
                .Include(s => s.TodoTask)
                .FirstOrDefaultAsync(s => s.Id == subTaskId && s.TodoTask!.UserId == userId);
            if (sub == null) return;

            _context.SubTasks.Remove(sub);
            await _context.SaveChangesAsync();
        }

        public async Task AddFocusMinutesAsync(int taskId, int minutes, string userId)
        {
            var task = await _context.TodoTasks.FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);
            if (task == null || minutes <= 0) return;

            task.FocusMinutes += minutes;
            await _context.SaveChangesAsync();
        }

        public async Task<AnalyticsViewModel> GetAnalyticsAsync(string userId)
        {
            var tasks = await _context.TodoTasks.Where(t => t.UserId == userId).ToListAsync();

            var last7Days = Enumerable.Range(0, 7)
                .Select(i => DateTime.Today.AddDays(-6 + i))
                .ToDictionary(
                    d => d.ToString("dd.MM"),
                    d => tasks.Count(t => t.CompletedAt.HasValue && t.CompletedAt.Value.Date == d)
                );

            var byCategory = tasks
                .GroupBy(t => t.Category.ToString())
                .ToDictionary(g => g.Key, g => g.Count());

            return new AnalyticsViewModel
            {
                TotalTasks = tasks.Count,
                CompletedTasks = tasks.Count(t => t.IsCompleted),
                OverdueTasks = tasks.Count(t => !t.IsCompleted && t.DueDate.HasValue && t.DueDate.Value < DateTime.Now),
                TotalFocusMinutes = tasks.Sum(t => t.FocusMinutes),
                TasksByCategory = byCategory,
                CompletedLast7Days = last7Days
            };
        }
    }
}
