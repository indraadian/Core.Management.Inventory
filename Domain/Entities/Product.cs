using Domain.Abstractions;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Product : AuditableEntity
{
    private readonly List<Item> _items = new();

    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public IReadOnlyCollection<Item> Items => _items.AsReadOnly();

    public Product() { } // Parameterless constructor for EF Core
    private Product(string name, string description, List<Item> items, bool isActive)
    {
        this.Name = name;
        this.Description = description;
        this.IsActive = isActive;
        this._items.AddRange(items);
    }

    public static Product Create(
        string name,
        string description,
        decimal price,
        string currency,
        int stock,
        bool isActive = false)
    {

        var item = Item.Create(
            Price.Create(price, currency),
            stock);

        var items = new List<Item> { item };
        return new Product(name, description, items, isActive);
    }

    public void UpdateDetails(string name, string description)
    {
        this.Name = name;
        this.Description = description;
    }

    public void AddItem(Item item)
    {
        this._items.Add(item);
    }

    public void ActivateProduct()
    {
        this.IsActive = true;
    }

    public void DeactivateProduct()
    {
        this.IsActive = false;
    }
}
