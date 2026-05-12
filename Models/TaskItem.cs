namespace ZenitApp.Models
{
    public class Habit
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int Streak { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}