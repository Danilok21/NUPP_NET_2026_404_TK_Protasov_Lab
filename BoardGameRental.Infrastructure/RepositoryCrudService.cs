using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BoardGameRental.Common;
using BoardGameRental.Infrastructure.Models;

namespace BoardGameRental.Infrastructure;

public sealed class RepositoryCrudService<T> : ICrudServiceAsync<T> where T : class, IDatabaseRecord
{
    private readonly IRepository<T> repository;
    private readonly SemaphoreSlim gate = new(1, 1);

    public RepositoryCrudService(IRepository<T> repository)
    {
        this.repository = repository;
    }

    public Task<bool> CreateAsync(T element) => InOrder(async () =>
    {
        ArgumentNullException.ThrowIfNull(element);
        if (await repository.FindByGuidAsync(element.Id).ConfigureAwait(false) is not null)
        {
            return false;
        }

        await repository.AddAsync(element).ConfigureAwait(false);
        return true;
    });

    public Task<T> ReadAsync(Guid id) => InOrder(async () =>
        await repository.FindByGuidAsync(id).ConfigureAwait(false)
        ?? throw new KeyNotFoundException($"Запис {id} не знайдено."));

    public Task<IEnumerable<T>> ReadAllAsync() => InOrder(repository.GetAllAsync);

    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        long skip = (long)(page - 1) * amount;
        return skip <= int.MaxValue
            ? InOrder(() => repository.GetPageAsync((int)skip, amount))
            : Task.FromResult<IEnumerable<T>>(Array.Empty<T>());
    }

    public Task<bool> UpdateAsync(T element) => InOrder(async () =>
    {
        ArgumentNullException.ThrowIfNull(element);
        T? current = await repository.FindByGuidAsync(element.Id).ConfigureAwait(false);
        if (current is null || current.GetType() != element.GetType())
        {
            return false;
        }

        element.DatabaseId = current.DatabaseId;
        await repository.Update(element).ConfigureAwait(false);
        return true;
    });

    public Task<bool> RemoveAsync(T element) => InOrder(async () =>
    {
        ArgumentNullException.ThrowIfNull(element);
        T? current = await repository.FindByGuidAsync(element.Id).ConfigureAwait(false);
        if (current is null)
        {
            return false;
        }

        await repository.Delete(current).ConfigureAwait(false);
        return true;
    });

    public Task<bool> SaveAsync() => InOrder(async () =>
    {
        await repository.SaveChangesAsync().ConfigureAwait(false);
        return true;
    });

    public IEnumerator<T> GetEnumerator()
    {
        gate.Wait();
        try
        {
            return repository.GetSnapshot().GetEnumerator();
        }
        finally
        {
            gate.Release();
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private async Task<TResult> InOrder<TResult>(Func<Task<TResult>> action)
    {
        await gate.WaitAsync().ConfigureAwait(false);
        try
        {
            return await action().ConfigureAwait(false);
        }
        finally
        {
            gate.Release();
        }
    }
}
