namespace HaladoProgBeadando.Requests
{
    public class SubjectRegisterRequest
    {
        public required string Code { get; set; }
        public required string Name { get; set; }
        public int Credit { get; set; } = 0;
    }
}
