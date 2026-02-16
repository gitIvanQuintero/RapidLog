using BCrypt.Net;
using RapidLog.Domain.Entities;
using RapidLog.Infrastructure.Data;

namespace RapidLog.Infrastructure.Seed;

public class UsersSeeder : ISeeder
{
    private readonly RapidLogDbContext _context;

    public UsersSeeder(RapidLogDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        if (_context.Users.Any()) return;

        var admin = new User
        {
            Email = "admin@rapidlog.com",
            Role = "SuperAdmin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123*")
        };

        _context.Users.Add(admin);
        await _context.SaveChangesAsync();
    }
}
