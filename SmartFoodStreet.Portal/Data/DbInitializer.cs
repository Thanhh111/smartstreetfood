using Microsoft.AspNetCore.Identity;

namespace SmartFoodStreet.Portal.Data;

public static class DbInitializer
{
    public static async Task SeedRolesAndUsersAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        string[] roles = { "Admin", "Owner" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Admin demo account
        var adminEmail = "admin@smartfoodstreet.local";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // Owner demo account
        var ownerEmail = "owner@smartfoodstreet.local";
        var ownerUser = await userManager.FindByEmailAsync(ownerEmail);

        if (ownerUser == null)
        {
            ownerUser = new IdentityUser
            {
                UserName = ownerEmail,
                Email = ownerEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(ownerUser, "Owner@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(ownerUser, "Owner");
            }
        }
    }
}