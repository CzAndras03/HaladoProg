using HaladoProgBeadando.Data;

namespace HaladoProgBeadando.Requests
{
    public class CourseUpdateRequest
    {
        public string? CourseCode { get; set; }
        public string? SubjectCode { get; set; }
        public string? Semester { get; set; }
        public int? MaxStudents { get; set; }
        public long[]? AssignedStudents { get; set; }
        public CourseType? Type { get; set; }
        public Form? Form { get; set; }
        public int? WeeklyHours { get; set; }
        public int? SemesterHours { get; set; }
    }
}
