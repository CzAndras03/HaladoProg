using HaladoProgBeadando.Data;

namespace HaladoProgBeadando.Requests
{
    public class CourseRegisterRequest
    {
        public required string CourseCode { get; set; }
        public required string SubjectCode { get; set; }
        public required string Semester { get; set; }
        public required int MaxStudents { get; set; }
        public required CourseType Type { get; set; }
        public required Form Form { get; set; }
        public int? WeeklyHours { get; set; } = 0;
        public int? SemesterHours { get; set; } = 0;
        public required long[] AssignedTeachers { get; set; } = Array.Empty<long>();
    }
}
