using Domain.Abstractions;

namespace Domain.Entities;

public class Inventory : AuditableEntity
{
    public int Quantity { get; private set; }
    public Guid ItemId { get; private set; }
    public Item Item { get; private set; } = null!;

    public Inventory() { }

    private Inventory(int quantity)
    {
        this.Quantity = quantity;
    }

    public static Inventory Create(int quantity)
    {
        return new Inventory(quantity);
    }

    public void UpdateQuantity(int newQuantity)
    {
        this.Quantity = newQuantity;
    }
}
