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
}
