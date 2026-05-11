namespace HaladoProgBeadando.Data
{
    public enum CourseType
    {
        Elmelet,
        Gyakorlat,
        Labor
    }
    public enum Form
    {
        Nappalis,
        Levelezos,
        TagozatNelkuli
    }
    public class CourseEntity : BaseEntity
    {
        public required string CourseCode { get; set; }
        public required string SubjectCode { get; set; }
        public required string Semester { get; set; }
        public required int MaxStudents { get; set; }
        public long[]? AssignedStudents { get; set; } = Array.Empty<long>();
        public required CourseType Type { get; set; }
        public required Form Form { get; set; }
        public int? WeeklyHours { get; set; } = 0;
        public int? SemesterHours { get; set; } = 0;
        public required long[] AssignedTeachers { get; set; } = Array.Empty<long>();
    }
}
