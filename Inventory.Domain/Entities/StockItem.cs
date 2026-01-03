using System.ComponentModel;

namespace Inventory.Domain.Entities;

public sealed class StockItem 
{
    public Guid Id { get; set; }
    public string Sku {get; set; } = default!;
    public Guid WarehouseId {get; set; }
    public long Quantity {get; set; }
    public DateTimeOffsetConverter UpdatedAt {get; set; }
}