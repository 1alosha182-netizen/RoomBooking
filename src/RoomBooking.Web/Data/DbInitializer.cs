using RoomBooking.Web.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace RoomBooking.Web.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        await context.Database.MigrateAsync();

        string[] roles = ["Employee", "Admin"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var adminEmail = configuration["AdminSeed:Email"];
        var adminPassword = configuration["AdminSeed:Password"];
        var adminFullName = configuration["AdminSeed:FullName"] ?? "System Admin";

        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = adminFullName,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
        }

        if (!await context.Rooms.AnyAsync())
        {
            var rooms = new List<Room>
            {
                new() { Name = "Milan", Floor = 1, Capacity = 6, HasProjector = true, HasTv = false, IsActive = true },
                new() { Name = "Rome", Floor = 1, Capacity = 12, HasProjector = true, HasTv = true, IsActive = true },
                new() { Name = "Venice", Floor = 2, Capacity = 4, HasProjector = false, HasTv = true, IsActive = true },
                new() { Name = "Florence", Floor = 2, Capacity = 8, HasProjector = true, HasTv = false, IsActive = true },
                new() { Name = "Naples", Floor = 3, Capacity = 20, HasProjector = true, HasTv = true, IsActive = true }
            };

            context.Rooms.AddRange(rooms);
            await context.SaveChangesAsync();
        }
    }
}
