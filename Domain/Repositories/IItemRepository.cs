using Domain.Entities;

namespace Domain.Repositories;
public interface IItemRepository : IRepository<Item>
{
    Task<IEnumerable<Item>> GetItemByProductIdAsync(Guid ProductId, CancellationToken cancellationToken = default);
}
