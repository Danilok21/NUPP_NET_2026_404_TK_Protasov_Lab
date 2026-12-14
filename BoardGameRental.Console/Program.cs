using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BoardGameRental.Infrastructure;
using BoardGameRental.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace BoardGameRental.Demo;

public static class Program
{
    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string path = args.Length == 0 ? "lab3-rental.db" : args[0];
        await using var db = BoardGameRentalContextFactory.Open(path);
        await db.Database.MigrateAsync();
        await AddDemoDataAsync(db);

        var repository = new EfRepository<CatalogItemModel>(db);
        var service = new RepositoryCrudService<CatalogItemModel>(repository);

        Console.WriteLine("Лабораторна робота №3. Прокат настільних ігор");
        Console.WriteLine($"SQLite: {Path.GetFileName(path)}");
        Console.WriteLine($"Міграція: {(await db.Database.GetAppliedMigrationsAsync()).Last()}");
        Console.WriteLine();

        var temporaryGame = new BoardGameModel
        {
            Title = "Пробна гра", DailyRate = 25m, MinimumAge = 8,
            MinPlayers = 2, MaxPlayers = 4, DurationMinutes = 30
        };
        bool created = await service.CreateAsync(temporaryGame);
        await service.SaveAsync();
        var added = await service.ReadAsync(temporaryGame.Id);
        Console.WriteLine($"Create / Read: {added.Title}, тариф {added.DailyRate:0} грн (додано: {Yes(created)}).");

        added.DailyRate = 35m;
        bool updated = await service.UpdateAsync(added);
        await service.SaveAsync();
        var edited = await service.ReadAsync(added.Id);
        Console.WriteLine($"Update: новий тариф {edited.DailyRate:0} грн (оновлено: {Yes(updated)}).");

        bool removed = await service.RemoveAsync(edited);
        await service.SaveAsync();
        Console.WriteLine($"Delete: пробну гру видалено ({Yes(removed)}).");

        var catalog = (await service.ReadAllAsync()).ToArray();
        Console.WriteLine($"ReadAll: у каталозі {catalog.Length} позиції.");
        Console.WriteLine("Сторінка 1 (2 позиції):");
        foreach (var item in await service.ReadAllAsync(page: 1, amount: 2))
        {
            Console.WriteLine($"  {item.Title} ({item.DailyRate:0} грн/доба)");
        }

        var gameWithExpansions = await db.BoardGames.AsNoTracking().Include(game => game.Expansions)
            .SingleAsync(game => game.Title == "Мандрівні острови");
        Console.WriteLine($"1:N: «{gameWithExpansions.Title}» має {gameWithExpansions.Expansions.Count} доповнення.");

        var customer = await db.RentalCustomers.AsNoTracking().Include(item => item.Card).SingleAsync();
        Console.WriteLine($"1:1: {customer.FullName}, картка {customer.MemberNumber}, пункт {customer.Card?.PickupPoint}.");
    }

    private static string Yes(bool value) => value ? "так" : "ні";

    private static async Task AddDemoDataAsync(BoardGameRentalContext db)
    {
        if (await db.BoardGames.AnyAsync())
        {
            return;
        }

        var islands = new BoardGameModel
        {
            Title = "Мандрівні острови", DailyRate = 45m, MinimumAge = 10,
            MinPlayers = 2, MaxPlayers = 4, DurationMinutes = 60,
            Expansions =
            {
                new GameExpansionModel
                {
                    Title = "Маяки півночі", DailyRate = 25m, MinimumAge = 10,
                    NewScenarios = 4, AdditionalPlayerSlots = 1
                },
                new GameExpansionModel
                {
                    Title = "Далекі береги", DailyRate = 30m, MinimumAge = 10,
                    NewScenarios = 5, AdditionalPlayerSlots = 0
                }
            }
        };
        var forest = new BoardGameModel
        {
            Title = "Лісові стежки", DailyRate = 35m, MinimumAge = 8,
            MinPlayers = 2, MaxPlayers = 5, DurationMinutes = 35
        };
        db.BoardGames.AddRange(islands, forest);
        db.RentalCustomers.Add(new RentalCustomerModel
        {
            FullName = "Олена Коваль", Email = "renter@example.com", MemberNumber = "R-001",
            Card = new RentalCardModel { PickupPoint = "Центр", IsActive = true }
        });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
    }
}
