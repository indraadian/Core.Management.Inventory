using Domain.Abstractions;
using Domain.Repositories;
using Infrastructures.Persistence;
using System.Linq.Expressions;

namespace Infrastructures.Repositories;
public class SystemRepository<T> : ISystemRepository<T> where T : Entity, IAggregateRoot
{
    protected readonly SystemDbContext SystemContext;

    public SystemRepository(SystemDbContext sytemContext)
    {
        SystemContext = sytemContext;
    }

    public Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public void DeletePermanent(T entity)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsAnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public void MarkDeleted(T entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public void Update(T entity)
    {
        throw new NotImplementedException();
    }
}