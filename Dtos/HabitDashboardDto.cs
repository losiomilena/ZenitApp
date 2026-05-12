namespace ZenitApp.Dtos
{
    public class HabitDashboardDto
    {
        public int TotalHabits { get; set; }
        public int TotalCompletions { get; set; }
        public int MaxStreak { get; set; }
        public double CompletionRate { get; set; }

        public Dictionary<DateTime, int> Calendar { get; set; }
    }
}
