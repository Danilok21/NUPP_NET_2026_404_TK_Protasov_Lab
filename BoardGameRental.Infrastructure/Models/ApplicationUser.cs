using System;
using Microsoft.AspNetCore.Identity;

namespace BoardGameRental.Infrastructure.Models;

public sealed class ApplicationUser : IdentityUser
{
    public DateTimeOffset RegisteredAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
