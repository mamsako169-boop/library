using ActivityMonitoring.Application.Interfaces;
using ActivityMonitoring.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ActivityMonitoring.Infrastructure.Persistence;

/// <summary>Первичное наполнение БД: роли и тестовые пользователи.</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher hasher)
    {
        await db.Database.MigrateAsync();

        if (!await db.Roles.AnyAsync())
        {
            db.Roles.AddRange(
                new Role { Name = "Admin" },
                new Role { Name = "Analyst" },
                new Role { Name = "Operator" });
            await db.SaveChangesAsync();
        }

        if (!await db.Users.AnyAsync())
        {
            var admin = await db.Roles.FirstAsync(r => r.Name == "Admin");
            var analyst = await db.Roles.FirstAsync(r => r.Name == "Analyst");
            var operatorRole = await db.Roles.FirstAsync(r => r.Name == "Operator");

            db.Users.AddRange(
                new User { UserName = "admin", PasswordHash = hasher.Hash("admin123"), RoleId = admin.Id },
                new User { UserName = "analyst", PasswordHash = hasher.Hash("analyst123"), RoleId = analyst.Id },
                new User { UserName = "operator", PasswordHash = hasher.Hash("operator123"), RoleId = operatorRole.Id });
            await db.SaveChangesAsync();
        }
    }
}
