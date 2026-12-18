using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TodoApp.Services;

namespace TodoApp.Controllers
{
    [Authorize]
    public class AnalyticsController : Controller
    {
        private readonly ITodoService _todoService;

        public AnalyticsController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index()
        {
            var vm = await _todoService.GetAnalyticsAsync(CurrentUserId);
            return View(vm);
        }
    }
}
