namespace ZenitApp.Models
{
    public class HabitCompletion
    {
        public int Id { get; set; }

        public int HabitId { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow.Date;

        public Habit Habit { get; set; }
    }
}
