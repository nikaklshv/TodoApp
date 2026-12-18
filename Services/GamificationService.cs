using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Services
{
    public class GamificationService
    {
        private readonly ApplicationDbContext _context;

        public GamificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserStats> GetOrCreateStatsAsync(string userId)
        {
            var stats = await _context.UserStats.FirstOrDefaultAsync(s => s.UserId == userId);
            if (stats == null)
            {
                stats = new UserStats { UserId = userId };
                _context.UserStats.Add(stats);
                await _context.SaveChangesAsync();
            }
            return stats;
        }

        public async Task AwardTaskCompletionAsync(string userId, PriorityLevel priority)
        {
            var stats = await GetOrCreateStatsAsync(userId);

            int xp = priority switch
            {
                PriorityLevel.High => 50,
                PriorityLevel.Medium => 25,
                _ => 10
            };

            stats.TotalXp += xp;

            var today = DateTime.Today;
            if (stats.LastCompletedDate == null)
            {
                stats.CurrentStreak = 1;
            }
            else if (stats.LastCompletedDate.Value.Date == today.AddDays(-1))
            {
                stats.CurrentStreak++;
            }
            else if (stats.LastCompletedDate.Value.Date < today.AddDays(-1))
            {
                stats.CurrentStreak = 1;
            }

            stats.LastCompletedDate = today;
            await _context.SaveChangesAsync();
        }
    }
}
