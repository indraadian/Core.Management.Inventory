using Domain.Interfaces;
using Domain.Repositories;
using Infrastructures.Persistence;

namespace Infrastructures.Repositories;
public class UnitOfWork(
    InventoryDbContext context,
    SystemDbContext systemContext,
    IProductRepository product,
    IItemRepository items,
    IInventoryRepository inventories,
    IWarehouseRepository warehouses,
    ITenantRepository tenants) : IUnitOfWork
{
    public IProductRepository Products { get; } = product;

    public IItemRepository Items { get; } = items;

    public IInventoryRepository Inventories { get; } = inventories;

    public IWarehouseRepository Warehouses { get; } = warehouses;

    public ITenantRepository Tenants { get; } = tenants;

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task SystemSaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await systemContext.SaveChangesAsync(cancellationToken);
    }
}
