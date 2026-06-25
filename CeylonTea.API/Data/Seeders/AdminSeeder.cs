using CeylonTea.API.Constants;
using CeylonTea.API.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace CeylonTea.API.Data.Seeders;

public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

        // Seed Roles
        string[] roles = [AppRoles.Admin, AppRoles.Supervisor, AppRoles.Manager];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Created role: {Role}", role);
            }
        }

        // Seed Admin User
        const string adminEmail = "admin@ceylontea.com";
        const string adminPassword = "Admin@1234";

        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);

        if (existingAdmin is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "System",
                LastName = "Admin",
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await userManager.CreateAsync(admin, adminPassword);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, AppRoles.Admin);
                logger.LogInformation("Admin user seeded successfully");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    logger.LogError("Seeder error: {Error}", error.Description);
                }
            }
        }
    }
}