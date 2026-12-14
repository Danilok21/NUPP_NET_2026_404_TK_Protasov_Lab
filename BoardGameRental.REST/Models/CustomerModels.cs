using System.ComponentModel.DataAnnotations;

namespace BoardGameRental.REST.Models;

public sealed class CustomerRequest
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, StringLength(140)]
    public string Email { get; set; } = "";

    [Required, StringLength(24)]
    public string MemberNumber { get; set; } = "";
}

public sealed record CustomerResponse(Guid Id, string FullName, string Email, string MemberNumber);
