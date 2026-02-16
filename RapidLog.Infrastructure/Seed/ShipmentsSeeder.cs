using RapidLog.Domain.Entities;
using RapidLog.Infrastructure.Data;

namespace RapidLog.Infrastructure.Seed;

public class ShipmentsSeeder : ISeeder
{
    private readonly RapidLogDbContext _context;

    public ShipmentsSeeder(RapidLogDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        if (_context.Shipments.Any()) return;

        var shipments = new List<Shipment>
        {
            new() { Origin = "Bogotá", Destination = "Medellín", CreatedAt = DateTime.UtcNow },
            new() { Origin = "Cali", Destination = "Barranquilla", CreatedAt = DateTime.UtcNow }
        };

        _context.Shipments.AddRange(shipments);
        await _context.SaveChangesAsync();
    }
}
