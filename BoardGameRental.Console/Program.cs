using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoardGameRental.Common;

namespace BoardGameRental.Demo;

public static class Program
{
    public static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("uk-UA");

        const int gameCount = 1200;
        string filePath = args.Length == 0 ? "lab2-catalog.json" : args[0];
        ICrudServiceAsync<CatalogItem> catalog = new CrudServiceAsync<CatalogItem>(filePath);

        await Parallel.ForEachAsync(Enumerable.Range(0, gameCount), async (i, _) =>
        {
            BoardGame game = BoardGame.CreateNew();
            if (!await catalog.CreateAsync(game))
            {
                throw new InvalidOperationException("Не вдалося додати гру.");
            }

            if (i % 4 == 0 && !await catalog.CreateAsync(GameExpansion.CreateNew(game.Id)))
            {
                throw new InvalidOperationException("Не вдалося додати доповнення.");
            }
        });

        CatalogItem[] snapshot = (await catalog.ReadAllAsync()).ToArray();
        BoardGame[] games = snapshot.OfType<BoardGame>().ToArray();
        GameExpansion[] expansions = snapshot.OfType<GameExpansion>().ToArray();

        Console.WriteLine("Лабораторна робота №2. Прокат настільних ігор");
        Console.WriteLine($"Паралельно створено записів: {snapshot.Length}");
        Console.WriteLine($"Ігор: {games.Length}. Доповнень: {expansions.Length}.");
        Console.WriteLine($"Обхід через IEnumerable: {catalog.Count()} записів.");
        Console.WriteLine();
        Console.WriteLine("Показник                        |   Мін. |  Макс. |   Сер.");
        PrintStats("Ігри: тариф, грн/доба", games.Select(game => game.DailyRate));
        PrintStats("Ігри: мін. вік", games.Select(game => (decimal)game.MinimumAge));
        PrintStats("Ігри: мін. гравців", games.Select(game => (decimal)game.MinPlayers));
        PrintStats("Ігри: макс. гравців", games.Select(game => (decimal)game.MaxPlayers));
        PrintStats("Ігри: тривалість, хв", games.Select(game => (decimal)game.DurationMinutes));
        PrintStats("Доповнення: тариф, грн/доба", expansions.Select(item => item.DailyRate));
        PrintStats("Доповнення: мін. вік", expansions.Select(item => (decimal)item.MinimumAge));
        PrintStats("Доповнення: сценарії", expansions.Select(item => (decimal)item.NewScenarios));
        PrintStats("Доповнення: дод. місця", expansions.Select(item => (decimal)item.AdditionalPlayerSlots));

        Console.WriteLine();
        var page = await catalog.ReadAllAsync(page: 2, amount: 5);
        Console.WriteLine($"Пагінація: на сторінці 2 є {page.Count()} записів.");

        // AutoResetEvent подає робочому потоку сигнал, що знімок можна перевіряти.
        using var snapshotReady = new AutoResetEvent(false);
        int linkedExpansions = 0;
        var worker = new Thread(() =>
        {
            snapshotReady.WaitOne();
            var gameIds = games.Select(game => game.Id).ToHashSet();
            linkedExpansions = expansions.Count(item => gameIds.Contains(item.BaseGameId));
        });
        worker.Start();
        snapshotReady.Set();
        worker.Join();
        Console.WriteLine($"AutoResetEvent: підтверджено {linkedExpansions} зв’язків із грою.");

        bool[] saved = await Task.WhenAll(catalog.SaveAsync(), catalog.SaveAsync());
        Console.WriteLine($"Успішних збережень через SemaphoreSlim: {saved.Count(result => result)} з 2.");
        if (!saved.All(result => result))
        {
            Console.Error.WriteLine("Не вдалося зберегти каталог.");
            return 1;
        }

        Console.WriteLine($"Файл: {Path.GetFileName(filePath)}.");
        return 0;
    }

    private static void PrintStats(string label, IEnumerable<decimal> values)
    {
        decimal[] data = values.ToArray();
        Console.WriteLine($"{label,-30}  | {data.Min(),6:0.##} | {data.Max(),6:0.##} | {data.Average(),6:0.00}");
    }
}
