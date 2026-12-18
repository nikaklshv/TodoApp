using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    [Authorize]
    public class ApiTasksController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public ApiTasksController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? listId, [FromQuery] TaskCategory? category, [FromQuery] string? status)
        {
            var vm = await _todoService.GetDashboardAsync(CurrentUserId, listId, category, status, null);
            var result = vm.Tasks.Select(t => new
            {
                t.Id,
                t.Title,
                t.Description,
                t.IsCompleted,
                Category = t.Category.ToString(),
                Priority = t.Priority.ToString(),
                t.DueDate,
                t.FocusMinutes
            });
            return Ok(result);
        }


        [HttpPost("{id:int}/toggle")]
        public async Task<IActionResult> Toggle(int id)
        {
            await _todoService.ToggleCompleteAsync(id, CurrentUserId);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _todoService.DeleteTaskAsync(id, CurrentUserId);
            return NoContent();
        }
    }
}
