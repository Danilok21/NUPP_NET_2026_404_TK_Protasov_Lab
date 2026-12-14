namespace BoardGameRental.REST.Models;

public sealed record AccountResponse(string Email, DateTimeOffset RegisteredAtUtc, IList<string> Roles);
