using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using BoardGameRental.Common;

namespace BoardGameRental.Demo;

public static class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("uk-UA");
        string filePath = args.Length == 0 ? "rental-catalog.json" : args[0];
        var storage = new CrudService<CatalogItem>();
        ICrudService<CatalogItem> catalog = storage;

        var game = new BoardGame("Мандрівні острови", 45m, 10, 2, 4, 60);
        var expansion = new GameExpansion("Маяки півночі", 25m, 10, game.Id, 4, 1);
        var secondGame = new BoardGame("Лісові стежки", 35m, 8, 2, 5, 35);

        Console.WriteLine("ПРОКАТ НАСТІЛЬНИХ ІГОР");
        Console.WriteLine();
        Console.WriteLine("[Create] Додано гру, доповнення та ще одну гру.");
        catalog.Create(game);
        catalog.Create(expansion);
        catalog.Create(secondGame);
        Console.WriteLine("[ReadAll] Каталог після додавання:");
        foreach (var item in catalog.ReadAll())
        {
            Console.WriteLine($"  {item.ToDisplayLine()}");
        }

        Console.WriteLine();
        Console.WriteLine($"[Read] За ідентифікатором: {catalog.Read(game.Id).Title}");
        Console.WriteLine($"[Метод] Прокат гри на 3 доби: {game.CalculateRentalCost(3):0.00} грн.");
        Console.WriteLine($"[Статичний метод] Тариф 45 грн допустимий: {(CatalogItem.IsValidDailyRate(45m) ? "так" : "ні")}.");

        var updatedGame = new BoardGame(game.Title, 50m, game.MinimumAge, 2, 5, 60) { Id = game.Id };
        catalog.Update(updatedGame);
        Console.WriteLine($"[Update] Новий тариф: {catalog.Read(game.Id).DailyRate:0.00} грн/доба.");
        catalog.Remove(secondGame);
        Console.WriteLine($"[Remove] Видалено «{secondGame.Title}». Залишилось: {catalog.ReadAll().Count()}.");

        var customer = new RentalCustomer("Олена Коваль", "old@example.com", "R-001");
        customer.EmailChanged += (changed, oldEmail) =>
            Console.WriteLine($"[Подія] {changed.FullName}: {oldEmail} -> {changed.Email}");
        customer.ChangeEmail("new@example.com");

        Console.WriteLine();
        storage.Save(filePath);
        Console.WriteLine($"[Save] Каталог збережено у {Path.GetFileName(filePath)}.");

        var restored = new CrudService<CatalogItem>();
        restored.Load(filePath);
        var restoredGame = (BoardGame)restored.Read(game.Id);
        var restoredExpansion = (GameExpansion)restored.Read(expansion.Id);
        Console.WriteLine($"[Load] В окремому сервісі відновлено записів: {restored.ReadAll().Count()}.");
        Console.WriteLine($"  Гра: {restoredGame.Title} | до {restoredGame.MaxPlayers} гравців.");
        Console.WriteLine($"  Доповнення: {restoredExpansion.Title} | сценаріїв: {restoredExpansion.NewScenarios}.");
        Console.WriteLine($"  Зв’язок із базовою грою: {(restoredExpansion.BaseGameId == restoredGame.Id ? "відновлено" : "втрачено")}.");
    }
}
