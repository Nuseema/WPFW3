
using Microsoft.AspNetCore.Identity;

namespace WPFW3.Data;

public static class IdentitySeeder
{
    public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = { "Gast", "Editor", "Admin" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    public static async Task SeedTestUsersAsync(
        UserManager<IdentityUser> userManager,
        IConfiguration configuration)
    {
        var users = new[]
        {
            new
            {
                Email = configuration["Seed:EditorEmail"],
                Password = configuration["Seed:EditorPassword"],
                Role = "Editor"
            },
            new
            {
                Email = configuration["Seed:AdminEmail"],
                Password = configuration["Seed:AdminPassword"],
                Role = "Admin"
            }
        };

        foreach (var userData in users)
        {
            if (string.IsNullOrWhiteSpace(userData.Email) ||
                string.IsNullOrWhiteSpace(userData.Password))
            {
                continue;
            }

            var user = await userManager.FindByEmailAsync(userData.Email);

            if (user == null)
            {
                user = new IdentityUser
                {
                    UserName = userData.Email,
                    Email = userData.Email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, userData.Password);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        $"Could not create seed user {userData.Email}: " +
                        string.Join(", ", result.Errors.Select(error => error.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(user, userData.Role))
            {
                var result = await userManager.AddToRoleAsync(user, userData.Role);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        $"Could not assign role {userData.Role}: " +
                        string.Join(", ", result.Errors.Select(error => error.Description)));
                }
            }
        }
    }
}
