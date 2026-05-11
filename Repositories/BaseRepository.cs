using HaladoProgBeadando.Data;
using Microsoft.EntityFrameworkCore;

namespace HaladoProgBeadando.Repositories;

public class BaseRepository<T>(ApplicationContext context) where T : BaseEntity
{
    protected readonly DbSet<T> DbSet = context.Set<T>();

    public virtual async Task CreateAsync(T entity, bool save = true)
    {
        await DbSet.AddAsync(entity);
        if (save) await context.SaveChangesAsync();
    }

    public virtual Task<T?> GetByIdAsync(long id)
    {
        return DbSet.SingleOrDefaultAsync(s => s.Id == id);
    }

    public virtual Task<bool> Exists(long id)
    {
        return DbSet.AnyAsync(s => s.Id == id);
    }

    public virtual async Task DeleteAsync(T entity, bool save = true)
    {
        DbSet.Remove(entity);
        if (save) await context.SaveChangesAsync();
    }

    public virtual async Task UpdateAsync(T entity, bool save = true)
    {
        context.Update(entity);
        if (save) await context.SaveChangesAsync();
    }

    public virtual Task<List<T>> GetAllAsync()
    {
        return DbSet.ToListAsync();
    }

    public bool IsEmpty()
    {
        return DbSet.ToList().Count == 0;
    }
}
