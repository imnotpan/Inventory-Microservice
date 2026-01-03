using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Inventory.Infrastructure.Persistence;

public sealed class InventoryDbContextFactory : IDesignTimeDbContextFactory<InventoryDbContext>
{
    public InventoryDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("INVENTORY_DB") 
            ?? "Host=localhost;Port=5432;Database=inventorydb;Username=inventory;Password=inventory";
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseNpgsql(cs)
            .Options;

        return new InventoryDbContext(options);
    }
}