using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models
{
    public class SubTask
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public int TodoTaskId { get; set; }
        public TodoTask? TodoTask { get; set; }
    }
}
