using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace BoardGameRental.Common;

public sealed class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class, IIdentifiable
{
    private readonly Dictionary<Guid, T> items = new();
    private readonly object itemsLock = new();
    private readonly SemaphoreSlim saveSemaphore = new(1, 1);
    private readonly string filePath;

    public CrudServiceAsync(string filePath)
    {
        this.filePath = Path.GetFullPath(filePath);
    }

    public Task<bool> CreateAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        // lock захищає колекцію від одночасних змін.
        lock (itemsLock)
        {
            return Task.FromResult(items.TryAdd(element.Id, element));
        }
    }

    public Task<T> ReadAsync(Guid id)
    {
        lock (itemsLock)
        {
            return items.TryGetValue(id, out T? item)
                ? Task.FromResult(item)
                : Task.FromException<T>(new KeyNotFoundException($"Запис {id} не знайдено."));
        }
    }

    public Task<IEnumerable<T>> ReadAllAsync() =>
        Task.FromResult<IEnumerable<T>>(GetSnapshot());

    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        T[] snapshot = GetSnapshot();
        long offset = (long)(page - 1) * amount;
        if (offset >= snapshot.Length)
        {
            return Task.FromResult<IEnumerable<T>>(Array.Empty<T>());
        }

        return Task.FromResult<IEnumerable<T>>(snapshot.Skip((int)offset).Take(amount).ToArray());
    }

    public Task<bool> UpdateAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        lock (itemsLock)
        {
            if (!items.ContainsKey(element.Id))
            {
                return Task.FromResult(false);
            }

            items[element.Id] = element;
            return Task.FromResult(true);
        }
    }

    public Task<bool> RemoveAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        lock (itemsLock)
        {
            return Task.FromResult(items.Remove(element.Id));
        }
    }

    public async Task<bool> SaveAsync()
    {
        // SemaphoreSlim дозволяє лише одне збереження за раз у цьому сервісі.
        await saveSemaphore.WaitAsync().ConfigureAwait(false);
        string temporaryPath = $"{filePath}.{Guid.NewGuid():N}.tmp";

        try
        {
            T[] snapshot = GetSnapshot();
            await using (var stream = new FileStream(temporaryPath, FileMode.CreateNew,
                FileAccess.Write, FileShare.None, 4096, FileOptions.Asynchronous))
            {
                await JsonSerializer.SerializeAsync(stream, snapshot).ConfigureAwait(false);
            }

            // Готовий файл замінює попередній тільки після завершення запису.
            File.Move(temporaryPath, filePath, overwrite: true);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
        finally
        {
            try
            {
                File.Delete(temporaryPath);
            }
            catch (IOException)
            {
                // Помилка видалення тимчасового файлу не змінює результат збереження.
            }
            catch (UnauthorizedAccessException)
            {
            }
            finally
            {
                saveSemaphore.Release();
            }
        }
    }

    public IEnumerator<T> GetEnumerator() =>
        ((IEnumerable<T>)GetSnapshot()).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private T[] GetSnapshot()
    {
        T[] snapshot;
        lock (itemsLock)
        {
            snapshot = items.Values.ToArray();
        }

        // Для сторінок використовуємо один і той самий порядок за Id.
        return snapshot.OrderBy(item => item.Id).ToArray();
    }
}
