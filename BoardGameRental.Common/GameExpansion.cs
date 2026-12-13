using System;

namespace BoardGameRental.Common;

public sealed class GameExpansion : CatalogItem
{
    public Guid BaseGameId { get; init; }
    public int NewScenarios { get; init; }
    public int AdditionalPlayerSlots { get; init; }

    // Конструктор
    public GameExpansion(string title, decimal dailyRate, int minimumAge,
        Guid baseGameId, int newScenarios, int additionalPlayerSlots)
        : base(title, dailyRate, minimumAge)
    {
        BaseGameId = baseGameId;
        NewScenarios = newScenarios;
        AdditionalPlayerSlots = additionalPlayerSlots;
    }

    public static GameExpansion CreateNew(Guid baseGameId = default)
    {
        var random = Random.Shared;
        return new GameExpansion($"Доповнення {random.Next(1000, 10000)}", random.Next(10, 51),
            random.Next(6, 17), baseGameId, random.Next(1, 11), random.Next(0, 4));
    }
}
