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
}
