using BoardGameRental.Infrastructure;
using BoardGameRental.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace BoardGameRental.REST.Identity;

internal sealed class RentalUserManager(
    IUserStore<ApplicationUser> store,
    IOptions<IdentityOptions> options,
    IPasswordHasher<ApplicationUser> hasher,
    IEnumerable<IUserValidator<ApplicationUser>> userValidators,
    IEnumerable<IPasswordValidator<ApplicationUser>> passwordValidators,
    ILookupNormalizer normalizer,
    IdentityErrorDescriber errors,
    IServiceProvider services,
    ILogger<UserManager<ApplicationUser>> logger,
    BoardGameRentalContext database)
    : UserManager<ApplicationUser>(store, options, hasher, userValidators, passwordValidators,
        normalizer, errors, services, logger)
{
    public override async Task<IdentityResult> CreateAsync(ApplicationUser user, string password)
    {
        await using var transaction = await database.Database.BeginTransactionAsync();
        IdentityResult result = await base.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            return result;
        }

        result = await AddToRoleAsync(user, RentalRoles.Member);
        if (result.Succeeded)
        {
            await transaction.CommitAsync();
        }

        return result;
    }
}
