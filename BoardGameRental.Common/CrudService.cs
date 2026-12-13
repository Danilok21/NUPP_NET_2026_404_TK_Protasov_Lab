using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace BoardGameRental.Common;

public sealed class CrudService<T> : ICrudService<T> where T : class, IIdentifiable
{
    private Dictionary<Guid, T> items = new();

    // Статичне поле з налаштуваннями серіалізації
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public void Create(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        items.Add(element.Id, element);
    }

    public T Read(Guid id) => items[id];

    public IEnumerable<T> ReadAll() => items.Values.ToArray();

    public void Update(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        _ = Read(element.Id);
        items[element.Id] = element;
    }

    public void Remove(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (!items.Remove(element.Id))
        {
            throw new KeyNotFoundException($"Запис {element.Id} не знайдено.");
        }
    }

    // Метод збереження колекції у файл JSON
    public void Save(string filePath)
    {
        string json = JsonSerializer.Serialize(items.Values.ToArray(), JsonOptions);
        File.WriteAllText(filePath, json);
    }

    // Метод завантаження колекції з файлу JSON
    public void Load(string filePath)
    {
        var loaded = JsonSerializer.Deserialize<T[]>(File.ReadAllText(filePath), JsonOptions)
            ?? throw new JsonException("Очікувався JSON-масив записів.");

        // Замінюємо колекцію лише після перевірки всіх записів.
        items = loaded.ToDictionary(
            item => item?.Id ?? throw new JsonException("Запис не може бути null."));
    }
}
