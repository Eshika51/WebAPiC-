
using ECommerce.Api.DAL;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repository;

public class CommonRepository<T> : ICommonRepository<T> where T : class
{
    private readonly ECommApiDbContext _context;

    public CommonRepository(ECommApiDbContext context)
    {
        _context = context;
    }

    public async Task<int> DeleteAsync(int id)
    {
        var entity = await _context.FindAsync<T>(id);
        if(entity == null)
        {
            return 0;
        }
        _context.Set<T>().Remove(entity);
        return await _context.SaveChangesAsync();
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task<T> GetDetailsAsync(int id)
    {
        return await _context.FindAsync<T>(id);
    }

    public async Task<int> InsertAsync(T entity)
    {
         _context.AddAsync<T>(entity);
        return await _context.SaveChangesAsync();
    }

    public async Task<int> UpdateAsync(T entity)
    {
        _context.Entry<T>(entity).State = EntityState.Modified;

        try
        {
            return await _context.SaveChangesAsync();
        }catch(DbUpdateConcurrencyException e)
        {
            return 0;
        }

    }
}
