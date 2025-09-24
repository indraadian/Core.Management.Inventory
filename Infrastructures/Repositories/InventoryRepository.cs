using Domain.Entities;
using Domain.Repositories;
using Infrastructures.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructures.Repositories;
public class InventoryRepository(InventoryDbContext context) : Repository<Inventory>(context), IInventoryRepository
{
    public async Task<IEnumerable<Inventory>> GetInventoryByItemIdAsync(
        Guid itemId,
        CancellationToken cancellationToken = default) =>
            await Context.Inventories.Where(i => i.ItemId == itemId).ToListAsync(cancellationToken);
}
