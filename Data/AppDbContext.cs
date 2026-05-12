using Microsoft.EntityFrameworkCore;
using ZenitApp.Models;

namespace ZenitApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Habit> Habits { get; set; }

        public DbSet<HabitCompletion> HabitCompletions { get; set; }
    }
}