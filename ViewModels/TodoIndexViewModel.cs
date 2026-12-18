using TodoApp.Models;

namespace TodoApp.ViewModels
{
    public class TodoIndexViewModel
    {
        public List<TodoList> Lists { get; set; } = new();
        public List<TodoTask> Tasks { get; set; } = new();
        public UserStats Stats { get; set; } = new();
        public int? SelectedListId { get; set; }
        public TaskCategory? SelectedCategory { get; set; }
        public string? SelectedStatus { get; set; }
        public string? SelectedSort { get; set; }
    }
}
