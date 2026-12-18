using TodoApp.Models;
using TodoApp.ViewModels;

namespace TodoApp.Services
{
    public interface ITodoService
    {
        Task<TodoIndexViewModel> GetDashboardAsync(string userId, int? listId, TaskCategory? category, string? status, string? sortBy);
        Task<List<TodoTask>> GetTodayTasksAsync(string userId);
        Task<List<TodoTask>> GetHistoryTasksAsync(string userId);
        Task<TodoTask?> GetTaskByIdAsync(int id, string userId);
        Task CreateListAsync(string title, string userId);
        Task DeleteListAsync(int id, string userId);
        Task CreateTaskAsync(TodoTask task, string userId);
        Task UpdateTaskAsync(TodoTask updated, string userId);
        Task ToggleCompleteAsync(int id, string userId);
        Task ArchiveTaskAsync(int id, string userId);
        Task RestoreTaskAsync(int id, string userId);
        Task DeleteTaskAsync(int id, string userId);
        Task AddSubTaskAsync(int taskId, string title, string userId);
        Task ToggleSubTaskAsync(int subTaskId, string userId);
        Task DeleteSubTaskAsync(int subTaskId, string userId);
        Task AddFocusMinutesAsync(int taskId, int minutes, string userId);
        Task<AnalyticsViewModel> GetAnalyticsAsync(string userId);
    }
}
