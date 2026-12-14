using BoardGameRental.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;

namespace BoardGameRental.REST.Identity;

internal static class IdentitySetup
{
    internal static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (string role in new[] { RentalRoles.Member, RentalRoles.Staff, RentalRoles.Admin })
        {
            if (!await roles.RoleExistsAsync(role))
            {
                RequireSuccess(await roles.CreateAsync(new IdentityRole(role)));
            }
        }

        await SeedAccountAsync(users, configuration, RentalRoles.Staff);
        await SeedAccountAsync(users, configuration, RentalRoles.Admin);
    }

    private static async Task SeedAccountAsync(UserManager<ApplicationUser> users,
        IConfiguration configuration, string role)
    {
        string? email = configuration[$"Bootstrap:{role}:Email"];
        string? password = configuration[$"Bootstrap:{role}:Password"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException($"Для ролі {role} потрібні email і пароль.");
        }

        var user = await users.FindByEmailAsync(email);
        if (user is not null)
        {
            if (!await users.IsInRoleAsync(user, role))
            {
                throw new InvalidOperationException($"Обліковий запис для ролі {role} вже існує без цієї ролі.");
            }
            return;
        }

        user = new ApplicationUser { UserName = email, Email = email };
        RequireSuccess(await users.CreateAsync(user, password));
        RequireSuccess(await users.AddToRoleAsync(user, role));
    }

    private static void RequireSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(error => error.Code)));
        }
    }
}
