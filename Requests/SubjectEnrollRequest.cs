namespace HaladoProgBeadando.Requests
{
    public class SubjectEnrollRequest
    {
        public long StudentId { get; set; }
        public long[] CourseIds { get; set; } = Array.Empty<long>();
    }
}