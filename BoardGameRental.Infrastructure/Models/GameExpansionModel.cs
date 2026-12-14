namespace BoardGameRental.Infrastructure.Models;

public sealed class GameExpansionModel : CatalogItemModel
{
    public int BaseGameId { get; set; }
    public BoardGameModel? BaseGame { get; set; }
    public int NewScenarios { get; set; }
    public int AdditionalPlayerSlots { get; set; }
}
