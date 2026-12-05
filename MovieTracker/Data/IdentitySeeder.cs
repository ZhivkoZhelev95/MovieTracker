
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using MovieTracker.Models;

namespace MovieTracker.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles = { "User", "Administrator" };

            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Failed to create role: {role}");
                    }
                }
            }
        }

        public static async Task SeedAdministratorAsync(
            IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var configuration = serviceProvider
                .GetRequiredService<IConfiguration>();

            var email = configuration["Administrator:Email"];
            var password = configuration["Administrator:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            var admin = await userManager.FindByEmailAsync(email);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, password);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Failed to create administrator account.");
                }
            }
            else if (!await userManager.IsInRoleAsync(admin, "Administrator"))
            {
                throw new InvalidOperationException(
                    "Administrator email is already used by a non-administrator account.");
            }

            if (!await userManager.IsInRoleAsync(admin, "Administrator"))
            {
                var result = await userManager.AddToRoleAsync(
                    admin, "Administrator");

                if (!result.Succeeded)
                {
                    await userManager.DeleteAsync(admin);

                    throw new InvalidOperationException(
                        "Failed to assign Administrator role.");
                }
            }
        }
    }
}