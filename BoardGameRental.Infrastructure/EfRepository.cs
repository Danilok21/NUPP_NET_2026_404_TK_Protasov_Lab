using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BoardGameRental.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace BoardGameRental.Infrastructure;

public sealed class EfRepository<T> : IRepository<T> where T : class, IDatabaseRecord
{
    private readonly BoardGameRentalContext context;
    private readonly DbSet<T> records;

    public EfRepository(BoardGameRentalContext context)
    {
        this.context = context;
        records = context.Set<T>();
    }

    public async Task<T> GetByIdAsync(int id) =>
        await records.FindAsync(id).ConfigureAwait(false)
        ?? throw new KeyNotFoundException($"Запис №{id} не знайдено.");

    public async Task<IEnumerable<T>> GetAllAsync() =>
        await ReadQuery().ToListAsync().ConfigureAwait(false);

    public async Task<IEnumerable<T>> GetPageAsync(int skip, int amount) =>
        await ReadQuery().Skip(skip).Take(amount).ToListAsync().ConfigureAwait(false);

    public async Task<T?> FindByGuidAsync(Guid id)
    {
        var tracked = context.ChangeTracker.Entries<T>()
            .FirstOrDefault(entry => entry.Entity.Id == id);
        if (tracked is not null)
        {
            return tracked.State == EntityState.Deleted ? null : tracked.Entity;
        }

        return await records.SingleOrDefaultAsync(record => record.Id == id).ConfigureAwait(false);
    }

    public async Task AddAsync(T entity) =>
        await records.AddAsync(entity).ConfigureAwait(false);

    public Task Update(T entity)
    {
        T? current = records.Local.SingleOrDefault(record => record.Id == entity.Id);
        if (current is null)
        {
            records.Update(entity);
        }
        else
        {
            context.Entry(current).CurrentValues.SetValues(entity);
        }
        return Task.CompletedTask;
    }

    public Task Delete(T entity)
    {
        records.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync().ConfigureAwait(false);
        context.ChangeTracker.Clear();
    }

    public IEnumerable<T> GetSnapshot() => ReadQuery().ToArray();

    private IQueryable<T> ReadQuery() =>
        records.AsNoTracking().OrderBy(entity => entity.DatabaseId);
}
