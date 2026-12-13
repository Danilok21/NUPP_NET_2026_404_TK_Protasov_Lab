using System;

namespace BoardGameRental.Common;

public sealed class BoardGame : CatalogItem
{
    public int MinPlayers { get; init; }
    public int MaxPlayers { get; init; }
    public int DurationMinutes { get; init; }

    // Конструктор із викликом конструктора базового класу
    public BoardGame(string title, decimal dailyRate, int minimumAge,
        int minPlayers, int maxPlayers, int durationMinutes)
        : base(title, dailyRate, minimumAge)
    {
        MinPlayers = minPlayers;
        MaxPlayers = maxPlayers;
        DurationMinutes = durationMinutes;
    }

    public static BoardGame CreateNew()
    {
        var random = Random.Shared;
        int minPlayers = random.Next(1, 4);
        return new BoardGame($"Гра {random.Next(1000, 10000)}", random.Next(25, 101),
            random.Next(6, 17), minPlayers, random.Next(minPlayers, 9), random.Next(20, 121));
    }
}
