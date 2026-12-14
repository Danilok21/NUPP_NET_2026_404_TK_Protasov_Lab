namespace BoardGameRental.Infrastructure.Models;

public sealed class RentalCardModel
{
    public int CustomerId { get; set; }
    public string PickupPoint { get; set; } = "";
    public bool IsActive { get; set; }
    public RentalCustomerModel? Customer { get; set; }
}
