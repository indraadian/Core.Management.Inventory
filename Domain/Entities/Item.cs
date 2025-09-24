using Domain.Abstractions;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Item : AuditableEntity
{
    private readonly List<Inventory> _inventories = new();

    public Price Price { get; private set; } = new Price();
    public Guid ProductId { get; private set; }

    public IReadOnlyCollection<Inventory> Inventories => _inventories.AsReadOnly();
    public Product Product { get; private set; } = null!;

    public Item() { }

    private Item(Price price, List<Inventory> inventories)
    {
        this.Price = price;
        this._inventories.AddRange(inventories);
    }

    public static Item Create(Price price, int stock)
    {
        var inventory = Inventory.Create(stock);
        var inventories = new List<Inventory> { inventory };
        return new Item(price, inventories);
    }

    public void UpdatePrice(Price newPrice)
    {
        this.Price = newPrice;
    }

    public void AddInventory(Inventory inventory)
    {
        this._inventories.Add(inventory);
    }
}
