namespace HaladoProgBeadando.Data
{
    public class NotificationEntity : BaseEntity
    {
        public long UserId { get; set; }
        public long CourseId { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
