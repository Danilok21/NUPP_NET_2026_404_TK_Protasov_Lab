using BoardGameRental.Infrastructure.Models;
using BoardGameRental.REST.Identity;
using BoardGameRental.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BoardGameRental.REST.Controllers;

[ApiController]
[Route("api/account")]
public sealed class AccountController(UserManager<ApplicationUser> users) : ControllerBase
{
    [HttpGet("me")]
    [Authorize(Policy = RentalRoles.SignedInMember)]
    public async Task<ActionResult<AccountResponse>> GetAccount()
    {
        var user = await users.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }

        return Ok(new AccountResponse(user.Email ?? "", user.RegisteredAtUtc,
            await users.GetRolesAsync(user)));
    }
}
