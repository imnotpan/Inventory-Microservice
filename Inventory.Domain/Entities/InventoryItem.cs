namespace Inventory.Domain.Entities;

public sealed class InventoryItem
{
    public Guid Id { get; set; }
    public string Sku {get; set; } = default!;
    public string Name { get; set; } = default!;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }

}


