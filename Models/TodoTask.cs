using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models
{
    public class TodoTask
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введіть назву завдання")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        public bool IsCompleted { get; set; }
        public bool IsArchived { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }
        public DateTime? DueDate { get; set; }

        public PriorityLevel Priority { get; set; } = PriorityLevel.Medium;
        public TaskCategory Category { get; set; } = TaskCategory.Personal;
        public RecurrenceType Recurrence { get; set; } = RecurrenceType.None;

        public int FocusMinutes { get; set; }

        public int TodoListId { get; set; }
        public TodoList? TodoList { get; set; }

        public string UserId { get; set; } = string.Empty;

        public ICollection<SubTask> SubTasks { get; set; } = new List<SubTask>();
    }
}
