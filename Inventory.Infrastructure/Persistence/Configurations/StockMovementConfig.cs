using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.Persistence.Configurations;

public sealed class StockMovementConfig : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> b)
    {
        b.ToTable("stock_movements");
        b.HasKey(x => x.Id);

        b.Property(x => x.Sku).HasMaxLength(64).IsRequired(); // SKU -> Stock Keeping Unit
        b.Property(x => x.WarehouseId).IsRequired();
        b.Property(x => x.Delta).IsRequired();
        b.Property(x => x.Reason).HasMaxLength(200).IsRequired();
        b.Property(x => x.CorrelationId).HasMaxLength(100);
        b.Property(x => x.OcurredAt).IsRequired();

        b.HasIndex(x => new { x.Sku, x.WarehouseId, x.OcurredAt });
        b.Property<uint>("xmin")
            .HasColumnType("xid")
            .IsConcurrencyToken()
            .ValueGeneratedOnAddOrUpdate();
    }
}
