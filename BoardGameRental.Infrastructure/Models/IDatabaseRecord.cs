using BoardGameRental.Common;

namespace BoardGameRental.Infrastructure.Models;

public interface IDatabaseRecord : IIdentifiable
{
    int DatabaseId { get; set; }
}
