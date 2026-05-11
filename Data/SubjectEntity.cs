namespace HaladoProgBeadando.Data
{
    public class SubjectEntity : BaseEntity
    {
        public required string Code { get; set; }
        public required string Name { get; set; }
        public int Credit { get; set; } = 0;
        public bool IsActive { get; set; } = true;
    }
}
