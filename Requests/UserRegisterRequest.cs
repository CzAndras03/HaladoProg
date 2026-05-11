using HaladoProgBeadando.Data;
using System.ComponentModel.DataAnnotations;

namespace HaladoProgBeadando.Requests
{
    public class UserRegisterRequest
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public required Role Role { get; set; }
        public bool IsLevelezos { get; set; } = false;
    }
}
