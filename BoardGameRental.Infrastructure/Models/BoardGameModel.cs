using System.Collections.Generic;

namespace BoardGameRental.Infrastructure.Models;

public sealed class BoardGameModel : CatalogItemModel
{
    public int MinPlayers { get; set; }
    public int MaxPlayers { get; set; }
    public int DurationMinutes { get; set; }
    public ICollection<GameExpansionModel> Expansions { get; set; } = new List<GameExpansionModel>();
}
