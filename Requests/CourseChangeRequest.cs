namespace HaladoProgBeadando.Requests
{
    public class CourseChangeRequest
    {
        public long StudentId { get; set; }
        public long FromCourseId { get; set; }
        public long ToCourseId { get; set; }
    }
}