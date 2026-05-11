namespace HaladoProgBeadando.Requests
{
    public class CourseScheduleRequest
    {
        public bool IsWeekly { get; set; }

        // Heti kurzusokhoz
        public DayOfWeek? DayOfWeek { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }

        // Specifikus kurzusokhoz
        public List<DateTime>? SpecificDates { get; set; }
    }
}
