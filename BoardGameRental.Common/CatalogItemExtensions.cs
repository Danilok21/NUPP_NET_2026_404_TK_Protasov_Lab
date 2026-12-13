namespace BoardGameRental.Common;

public static class CatalogItemExtensions
{
    // Метод розширення для позицій каталогу
    public static string ToDisplayLine(this CatalogItem item) =>
        $"{item.Title} ({item.GetType().Name}) | {item.MinimumAge}+ | {item.DailyRate:0.00} грн/доба";
}
