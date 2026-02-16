using Microsoft.Extensions.DependencyInjection;
using RapidLog.Infrastructure.Data;

namespace RapidLog.Infrastructure.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RapidLogDbContext>();

        var seeders = new ISeeder[]
        {
            new UsersSeeder(context),
            new ShipmentsSeeder(context)
        };

        foreach (var seeder in seeders)
            await seeder.SeedAsync();
    }
}
