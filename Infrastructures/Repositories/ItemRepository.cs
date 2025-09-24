using Domain.Entities;
using Domain.Repositories;
using Infrastructures.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructures.Repositories;
public class ItemRepository(InventoryDbContext context) : Repository<Item>(context), IItemRepository
{
    public async Task<IEnumerable<Item>> GetItemByProductIdAsync(Guid ProductId, CancellationToken cancellationToken = default) =>
         await Context.Items.Where(i => i.ProductId == ProductId).ToListAsync(cancellationToken);
}
