using System;
using System.Text.Json.Serialization;

namespace BoardGameRental.Common;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(BoardGame), "game")]
[JsonDerivedType(typeof(GameExpansion), "expansion")]
public abstract class CatalogItem : IIdentifiable
{
    // Статичне поле
    private static readonly decimal MinimumDailyRate;

    // Статичний конструктор
    static CatalogItem()
    {
        MinimumDailyRate = 10m;
    }

    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; init; }
    public decimal DailyRate { get; init; }
    public int MinimumAge { get; init; }

    // Конструктор
    protected CatalogItem(string title, decimal dailyRate, int minimumAge)
    {
        Title = title;
        DailyRate = dailyRate;
        MinimumAge = minimumAge;
    }

    // Статичний метод
    public static bool IsValidDailyRate(decimal rate) => rate >= MinimumDailyRate;

    // Метод екземпляра
    public decimal CalculateRentalCost(int days)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(days);
        return DailyRate * days;
    }
}
