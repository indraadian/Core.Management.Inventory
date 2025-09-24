using Domain.Entities;

namespace Domain.Repositories;
public interface IInventoryRepository : IRepository<Inventory>
{
    Task<IEnumerable<Inventory>> GetInventoryByItemIdAsync(Guid itemId, CancellationToken cancellationToken = default);
}
