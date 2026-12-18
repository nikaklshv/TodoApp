using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models
{
    public enum PriorityLevel
    {
        [Display(Name = "Низький")]
        Low = 1,
        [Display(Name = "Середній")]
        Medium = 2,
        [Display(Name = "Високий")]
        High = 3
    }

    public enum TaskCategory
    {
        [Display(Name = "Робота")]
        Work,
        [Display(Name = "Навчання")]
        Study,
        [Display(Name = "Особисте")]
        Personal,
        [Display(Name = "Інше")]
        Other
    }

    public enum RecurrenceType
    {
        [Display(Name = "Не повторювати")]
        None = 0,
        [Display(Name = "Щодня")]
        Daily = 1,
        [Display(Name = "Щотижня")]
        Weekly = 2
    }
}
