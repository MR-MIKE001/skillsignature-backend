using Microsoft.EntityFrameworkCore;
using skillSignature.Domain.Enums;  
using skillSignature.Infrastructure.Data;
using skillSignature.Domain.Entities;
namespace skillSignature.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        //if (await db.Users.AnyAsync(u => u.Role == UserRole.Admin)) return;

        var admin = new skillSignature.Domain.Entities.User
        {
            FullName = "Micheal A Ibrahim",
            Email = "Micheal.ibrahim@linksnigeria.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("64744067Uncle$1", workFactor: 12),
            Role = UserRole.Admin,
            IsActive = true,
        };
        db.Users.Add(admin);
        await db.SaveChangesAsync();
        Console.WriteLine("Admin seeded: admin@skillSignature.dev / Admin@123!");
    }
}
