namespace HaladoProgBeadando.Data
{
    public class CourseScheduleEntity : BaseEntity
    {
        public string CourseCode { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool NotificationSent { get; set; }

    }
}
