namespace BoardGameRental.REST.Identity;

internal static class RentalRoles
{
    internal const string Member = "Member";
    internal const string Staff = "Staff";
    internal const string Admin = "Admin";

    internal const string SignedInMember = "RentalMember";
    internal const string ManageCatalog = "ManageCatalog";
    internal const string DeleteRecords = "DeleteRecords";
}
