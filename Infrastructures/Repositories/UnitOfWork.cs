using Domain.Interfaces;
using Domain.Repositories;
using Infrastructures.Persistence;

namespace Infrastructures.Repositories;
public class UnitOfWork(
    InventoryDbContext context,
    IProductRepository product) : IUnitOfWork
{
    public IProductRepository Products { get; } = product;

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}
