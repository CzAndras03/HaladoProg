namespace HaladoProgBeadando.Data
{
    public enum Role
    {
        Student,
        Teacher,
        Admin
    }
    public class UserEntity : BaseEntity
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public string Password { get; set; } = string.Empty;
        public Role Role { get; set; }
        public bool IsLevelezos { get; set; } = false;
        public bool IsActive { get; set; } = true;
    }
}
