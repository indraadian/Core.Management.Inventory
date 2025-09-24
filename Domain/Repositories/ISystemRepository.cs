using Domain.Abstractions;
using System.Linq.Expressions;

namespace Domain.Repositories;

public interface ISystemRepository<T> where T : IAggregateRoot
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    Task<bool> IsAnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
    void MarkDeleted(T entity, CancellationToken cancellationToken = default);
    void Update(T entity);
    void DeletePermanent(T entity);
}
