using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using BoardGameRental.Common;

namespace BoardGameRental.Tests;

public static class Program
{
    public static async Task<int> Main()
    {
        (string Name, Func<Task> Run)[] tests =
        {
            ("Create, Read, Update, Remove", CrudOperations),
            ("Duplicate ID and missing record", DuplicateAndMissingId),
            ("Pagination and argument checks", Pagination),
            ("IEnumerable snapshot", EnumerationSnapshot),
            ("Parallel writes and duplicate IDs", ParallelWrites),
            ("Concurrent saves and valid JSON", ConcurrentSaves),
            ("Missing output directory", MissingDirectory)
        };

        int passed = 0;
        foreach (var test in tests)
        {
            try
            {
                await test.Run();
                Console.WriteLine($"PASS  {test.Name}");
                passed++;
            }
            catch (Exception exception)
            {
                Console.WriteLine($"FAIL  {test.Name}: {exception.Message}");
            }
        }

        Console.WriteLine($"Unit tests: {passed}/{tests.Length} passed.");
        return passed == tests.Length ? 0 : 1;
    }

    private static async Task CrudOperations()
    {
        var service = NewService();
        var game = NewGame(1, 25m);
        Check(await service.CreateAsync(game), "Create failed.");
        Check(ReferenceEquals(await service.ReadAsync(game.Id), game), "Wrong object read.");
        Check(await service.UpdateAsync(NewGame(1, 45m)), "Update failed.");
        Check((await service.ReadAsync(game.Id)).DailyRate == 45m, "Rate was not updated.");
        Check(await service.RemoveAsync(game), "Remove failed.");
        Check(!(await service.ReadAllAsync()).Any(), "Collection should be empty.");
    }

    private static async Task DuplicateAndMissingId()
    {
        var service = NewService();
        var game = NewGame(1, 25m);
        await service.CreateAsync(game);
        Check(!await service.CreateAsync(NewGame(1, 40m)), "Duplicate ID was accepted.");
        Check((await service.ReadAsync(game.Id)).DailyRate == 25m, "Duplicate replaced the record.");

        var missing = NewGame(2, 25m);
        Check(!await service.RemoveAsync(missing), "Removed a missing record.");
        Check(!await service.UpdateAsync(missing), "Updated a missing record.");
        await ExpectAsync<KeyNotFoundException>(() => service.ReadAsync(missing.Id));
    }

    private static async Task Pagination()
    {
        var service = NewService();
        foreach (int i in new[] { 4, 2, 5, 1, 3 })
        {
            await service.CreateAsync(NewGame(i, 30m));
        }

        for (int page = 1; page <= 3; page++)
        {
            Guid[] expected = Enumerable.Range(1, 5).Skip((page - 1) * 2).Take(2)
                .Select(i => NewGame(i, 30m).Id).ToArray();
            var actual = (await service.ReadAllAsync(page, 2)).Select(game => game.Id);
            Check(actual.SequenceEqual(expected), $"Incorrect page {page}.");
        }

        Check(!(await service.ReadAllAsync(int.MaxValue, int.MaxValue)).Any(), "Expected an empty page.");
        await ExpectAsync<ArgumentOutOfRangeException>(() => service.ReadAllAsync(0, 3));
        await ExpectAsync<ArgumentOutOfRangeException>(() => service.ReadAllAsync(1, 0));
    }

    private static async Task EnumerationSnapshot()
    {
        var service = NewService();
        await service.CreateAsync(NewGame(1, 25m));
        using var snapshot = service.GetEnumerator();
        await service.CreateAsync(NewGame(2, 35m));
        Check(snapshot.MoveNext() && !snapshot.MoveNext(), "An existing enumerator saw a later write.");
        Check(service.Count() == 2, "A new enumerator should see both records.");
    }

    private static async Task ParallelWrites()
    {
        var service = NewService();
        await Parallel.ForEachAsync(Enumerable.Range(1, 500), async (i, _) =>
        {
            Check(await service.CreateAsync(NewGame(i, 25m)), "Unique record was rejected.");
        });
        Check(service.Count() == 500, "Some concurrent writes were lost.");

        Task<bool>[] duplicates = Enumerable.Range(0, 32)
            .Select(_ => Task.Run(() => service.CreateAsync(NewGame(501, 25m)))).ToArray();
        Check((await Task.WhenAll(duplicates)).Count(created => created) == 1, "Only one duplicate writer should succeed.");
    }

    private static async Task ConcurrentSaves()
    {
        DirectoryInfo temp = Directory.CreateTempSubdirectory("rental-lab2-");
        try
        {
            string path = Path.Combine(temp.FullName, "catalog.json");
            var service = new CrudServiceAsync<CatalogItem>(path);
            var game = NewGame(1, 30m);
            var expansion = GameExpansion.CreateNew(game.Id);
            await service.CreateAsync(game);
            await service.CreateAsync(expansion);

            Check((await Task.WhenAll(service.SaveAsync(), service.SaveAsync(), service.SaveAsync())).All(ok => ok),
                "A concurrent save failed.");
            await using var stream = File.OpenRead(path);
            CatalogItem[]? records = await JsonSerializer.DeserializeAsync<CatalogItem[]>(stream);
            Check(records is { Length: 2 } && records.OfType<BoardGame>().Single().Id == game.Id
                && records.OfType<GameExpansion>().Single().BaseGameId == game.Id,
                "The saved catalog did not preserve the records and their types.");
            Check(temp.GetFiles().Length == 1, "A temporary file was left behind.");
        }
        finally
        {
            temp.Delete(recursive: true);
        }
    }

    private static async Task MissingDirectory()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "catalog.json");
        var service = new CrudServiceAsync<BoardGame>(path);
        Check(!await service.SaveAsync(), "Save should fail if the parent directory is missing.");
    }

    private static CrudServiceAsync<BoardGame> NewService() =>
        new(Path.Combine(Path.GetTempPath(), "rental-unused.json"));

    private static BoardGame NewGame(int id, decimal rate) =>
        new($"Game {id}", rate, 8, 2, 4, 40) { Id = new Guid(id, 0, 0, new byte[8]) };

    private static void Check(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static async Task ExpectAsync<TException>(Func<Task> run) where TException : Exception
    {
        try
        {
            await run();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
    }
}
