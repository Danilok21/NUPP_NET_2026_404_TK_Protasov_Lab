using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BoardGameRental.Infrastructure;

public interface IRepository<T> where T : class
{
    Task<T> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task Update(T entity);
    Task Delete(T entity);

    Task<T?> FindByGuidAsync(Guid id);
    Task<IEnumerable<T>> GetPageAsync(int skip, int amount);
    Task SaveChangesAsync();
    IEnumerable<T> GetSnapshot();
}
