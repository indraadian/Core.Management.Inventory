using Domain.Repositories;

namespace Domain.Interfaces;
public interface IUnitOfWork
{
    IProductRepository Products { get; }
    IItemRepository Items { get; }
    IInventoryRepository Inventories { get; }
    IWarehouseRepository Warehouses { get; }
    ITenantRepository Tenants { get; }
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
    Task SystemSaveChangesAsync(CancellationToken cancellationToken = default);
}
