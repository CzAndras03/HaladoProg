using HaladoProgBeadando.Data;
using Microsoft.EntityFrameworkCore;

namespace HaladoProgBeadando.Repositories;

public class UserRepository(ApplicationContext context) : BaseRepository<UserEntity>(context)
{
    public Task<bool> EmailExistsAsync(string email)
    {
        return DbSet.AnyAsync(e => e.Email == email);
    }

    public Task<bool> EmailExistsForOtherUserAsync(string email, long userId)
    {
        return DbSet.AnyAsync(e => e.Email == email && e.Id != userId);
    }
}
