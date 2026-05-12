using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZenitApp.Data;
using ZenitApp.Models;
using ZenitApp.Dtos;

namespace ZenitApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HabitsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HabitsController(AppDbContext context)
        {
            _context = context;
        }
//-----------------------------
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var habits = await _context.Habits.ToListAsync();

            return Ok(habits);
        }
//-----------------------------
        [HttpPost]
        public async Task<IActionResult> Create(Habit habit)
        {
            habit.CreatedAt = DateTime.UtcNow;
            habit.Streak = 0;

            _context.Habits.Add(habit);

            await _context.SaveChangesAsync();

            return Ok(habit);
        }

        //-----------------------------
        [HttpPost("{id}/complete")]
        public async Task<IActionResult> CompleteHabit(int id)
        {
            var habit = await _context.Habits.FindAsync(id);

            if (habit == null)
                return NotFound();

            var today = DateTime.UtcNow.Date;

            var alreadyCompleted = await _context.HabitCompletions
                .AnyAsync(x =>
                    x.HabitId == id &&
                    x.Date.Date == today
                );

            if (alreadyCompleted)
                return BadRequest("Ya completaste este hábito hoy");

            _context.HabitCompletions.Add(new HabitCompletion
            {
                HabitId = id,
                Date = today
            });

            await UpdateStreak(habit);

            await _context.SaveChangesAsync();

            return Ok(habit);
        }

        //-----------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var habit = await _context.Habits.FindAsync(id);

            if (habit == null)
                return NotFound();

            _context.Habits.Remove(habit);

            await _context.SaveChangesAsync();

            return Ok();
        }

        //-----------------------------
        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            var habits = await _context.Habits.ToListAsync();

            var completions = await _context.HabitCompletions
                .Include(x => x.Habit)
                .ToListAsync();

            var totalHabits = habits.Count;

            var totalCompletions = completions.Count;

            var maxStreak = habits.Any()
                ? habits.Max(x => x.Streak)
                : 0;

            //-----------------------------
            var today = DateTime.UtcNow.Date;

            var completedToday = completions
                .Count(c => c.Date.Date == today);

            //-----------------------------
            var completionRate = totalHabits == 0
                ? 0
                : Math.Round(
                    (double)completedToday / totalHabits * 100,
                    2
                );

            //-----------------------------
            var habitProgress = habits.Select(h => new
            {
                habit = h.Name,

                completionRate = Math.Round(
                    (double)completions.Count(c => c.HabitId == h.Id) / 21 * 100,
                    2
                )
            }); 


            //-----------------------------
            var calendar = completions
                .GroupBy(c => c.Date.Date)
                .ToDictionary(
                    g => g.Key.ToString("yyyy-MM-dd"),
                    g => g.Select(x => x.Habit.Name).ToList()
                );

            return Ok(new
            {
                totalHabits,
                totalCompletions,
                maxStreak,

                completionRate,

                habitProgress,

                calendar
            });
        }

        //-----------------------------
        [HttpGet("completions")]
        public async Task<IActionResult> GetCompletions()
        {
            var completions = await _context.HabitCompletions
                .Include(x => x.Habit)
                .ToListAsync();

            return Ok(completions);
        }

        //-----------------------------
        private async Task UpdateStreak(Habit habit)
        {
            var completions = await _context.HabitCompletions
                .Where(x => x.HabitId == habit.Id)
                .OrderByDescending(x => x.Date)
                .ToListAsync();

            int streak = 0;

            var today = DateTime.UtcNow.Date;

            foreach (var c in completions)
            {
                if (c.Date.Date == today.AddDays(-streak))
                {
                    streak++;
                }
                else
                {
                    break;
                }
            }

            habit.Streak = streak;
        }
    }
}