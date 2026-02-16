using Microsoft.EntityFrameworkCore;
using RapidLog.Domain.Entities;

namespace RapidLog.Infrastructure.Data;

public class RapidLogDbContext : DbContext
{
    public RapidLogDbContext(DbContextOptions<RapidLogDbContext> options)
        : base(options) { }

    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<User> Users => Set<User>();
}
