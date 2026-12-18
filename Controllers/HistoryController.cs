using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TodoApp.Services;

namespace TodoApp.Controllers
{
    [Authorize]
    public class HistoryController : Controller
    {
        private readonly ITodoService _todoService;

        public HistoryController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index()
        {
            var tasks = await _todoService.GetHistoryTasksAsync(CurrentUserId);
            return View(tasks);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            await _todoService.RestoreTaskAsync(id, CurrentUserId);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _todoService.DeleteTaskAsync(id, CurrentUserId);
            return RedirectToAction(nameof(Index));
        }
    }
}
