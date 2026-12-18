namespace TodoApp.Models
{
    public class UserStats
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int TotalXp { get; set; }
        public int CurrentStreak { get; set; }
        public DateTime? LastCompletedDate { get; set; }

        public int Level => (TotalXp / 200) + 1;
        public int XpInCurrentLevel => TotalXp % 200;
    }
}
