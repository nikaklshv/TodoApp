using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Controllers
{
    [Authorize]
    public class TodoController : Controller
    {
        private readonly ITodoService _todoService;

        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index(int? listId, TaskCategory? category, string? status, string? sortBy)
        {
            var vm = await _todoService.GetDashboardAsync(CurrentUserId, listId, category, status, sortBy);
            return View(vm);
        }

        public async Task<IActionResult> Today()
        {
            var tasks = await _todoService.GetTodayTasksAsync(CurrentUserId);
            return View(tasks);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var task = await _todoService.GetTaskByIdAsync(id, CurrentUserId);
            if (task == null) return NotFound();

            var vm = await _todoService.GetDashboardAsync(CurrentUserId, null, null, null, null);
            ViewBag.Lists = vm.Lists;
            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TodoTask task)
        {
            await _todoService.UpdateTaskAsync(task, CurrentUserId);
            TempData["ToastMessage"] = $"Завдання «{task.Title}» оновлено";
            TempData["ToastType"] = "info";
            return RedirectToAction(nameof(Index), new { listId = task.TodoListId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateList(string title)
        {
            await _todoService.CreateListAsync(title, CurrentUserId);
            TempData["ToastMessage"] = $"Список «{title}» створено";
            TempData["ToastType"] = "success";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteList(int id)
        {
            await _todoService.DeleteListAsync(id, CurrentUserId);
            TempData["ToastMessage"] = "Список видалено";
            TempData["ToastType"] = "danger";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTask(TodoTask task)
        {
            await _todoService.CreateTaskAsync(task, CurrentUserId);
            TempData["NewTaskId"] = task.Id;
            TempData["ToastMessage"] = $"Завдання «{task.Title}» створено";
            TempData["ToastType"] = "success";
            return RedirectToAction(nameof(Index), new { listId = task.TodoListId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleComplete(int id)
        {
            await _todoService.ToggleCompleteAsync(id, CurrentUserId);
            TempData["ToggledTaskId"] = id;
            TempData["ToastMessage"] = "Статус завдання оновлено";
            TempData["ToastType"] = "info";
            return Redirect(Request.Headers["Referer"].ToString() ?? Url.Action(nameof(Index))!);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ArchiveTask(int id)
        {
            await _todoService.ArchiveTaskAsync(id, CurrentUserId);
            TempData["ToastMessage"] = "Завдання перенесено в архів";
            TempData["ToastType"] = "info";
            return Redirect(Request.Headers["Referer"].ToString() ?? Url.Action(nameof(Index))!);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTask(int id)
        {
            await _todoService.DeleteTaskAsync(id, CurrentUserId);
            TempData["ToastMessage"] = "Завдання видалено";
            TempData["ToastType"] = "danger";
            return Redirect(Request.Headers["Referer"].ToString() ?? Url.Action(nameof(Index))!);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSubTask(int taskId, string title)
        {
            await _todoService.AddSubTaskAsync(taskId, title, CurrentUserId);
            return RedirectToAction(nameof(Edit), new { id = taskId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleSubTask(int subTaskId, int taskId)
        {
            await _todoService.ToggleSubTaskAsync(subTaskId, CurrentUserId);
            return RedirectToAction(nameof(Edit), new { id = taskId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSubTask(int subTaskId, int taskId)
        {
            await _todoService.DeleteSubTaskAsync(subTaskId, CurrentUserId);
            return RedirectToAction(nameof(Edit), new { id = taskId });
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> AddFocusTime(int taskId, int minutes)
        {
            await _todoService.AddFocusMinutesAsync(taskId, minutes, CurrentUserId);
            return Ok();
        }

        public async Task<IActionResult> ExportCsv(int? listId, TaskCategory? category, string? status)
        {
            var vm = await _todoService.GetDashboardAsync(CurrentUserId, listId, category, status, null);
            var sb = new StringBuilder();
            sb.AppendLine("Назва;Категорія;Пріоритет;Статус;Дедлайн;Фокус (хв)");

            foreach (var t in vm.Tasks)
            {
                var done = t.IsCompleted ? "Виконано" : "Активне";
                var due = t.DueDate?.ToString("dd.MM.yyyy HH:mm") ?? "-";
                sb.AppendLine($"\"{t.Title}\";{t.Category};{t.Priority};{done};{due};{t.FocusMinutes}");
            }

            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(bytes, "text/csv", $"tasks_{DateTime.Now:yyyyMMdd}.csv");
        }
    }
}
