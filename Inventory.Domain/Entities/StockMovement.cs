namespace Inventory.Domain.Entities;

public sealed class StockMovement
{
    public Guid Id {get; set;}
    public string Sku {get; set;} = default!;
    public Guid WarehouseId {get; set;}
    public long Delta {get; set;}
    public string Reason {get; set;} = default!;
    public string? CorrelationId {get; set;}
    public DateTimeOffset OcurredAt {get; set;}
}