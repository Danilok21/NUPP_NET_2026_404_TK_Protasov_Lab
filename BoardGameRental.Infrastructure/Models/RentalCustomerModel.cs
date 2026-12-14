using System;

namespace BoardGameRental.Infrastructure.Models;

public sealed class RentalCustomerModel : IDatabaseRecord
{
    public int DatabaseId { get; set; }
    public Guid Id { get; init; } = Guid.NewGuid();
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string MemberNumber { get; set; } = "";
    public RentalCardModel? Card { get; set; }
}
