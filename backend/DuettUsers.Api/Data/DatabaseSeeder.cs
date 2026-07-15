using DuettUsers.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DuettUsers.Api.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (await context.Users.AnyAsync()) return;

        var admin = new User
        {
            Name = "Administrador",
            Email = "admin@duett.com",
            Cpf = "52998224725",
            Role = UserRole.Administrator
        };

        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");
        context.Users.Add(admin);
        await context.SaveChangesAsync();
    }
}
