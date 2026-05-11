namespace HaladoProgBeadando.Requests
{
    public class SubjectUnenrollRequest
    {
        public long StudentId { get; set; }
        public string Semester { get; set; } = string.Empty;
    }
}