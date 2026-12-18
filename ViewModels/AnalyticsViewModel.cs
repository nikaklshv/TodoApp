namespace TodoApp.ViewModels
{
    public class AnalyticsViewModel
    {
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int OverdueTasks { get; set; }
        public int TotalFocusMinutes { get; set; }
        public Dictionary<string, int> TasksByCategory { get; set; } = new();
        public Dictionary<string, int> CompletedLast7Days { get; set; } = new();
    }
}
