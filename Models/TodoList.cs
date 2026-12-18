using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models
{
    public class TodoList
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введіть назву списку")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public ICollection<TodoTask> Tasks { get; set; } = new List<TodoTask>();
    }
}
