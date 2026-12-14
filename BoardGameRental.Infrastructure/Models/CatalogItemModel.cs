using System;

namespace BoardGameRental.Infrastructure.Models;

public abstract class CatalogItemModel : IDatabaseRecord
{
    public int DatabaseId { get; set; }
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public decimal DailyRate { get; set; }
    public int MinimumAge { get; set; }
}
