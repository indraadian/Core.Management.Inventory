using Domain.Abstractions;
using Domain.Repositories;
using Infrastructures.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructures.Repositories;
public class Repository<T> : IRepository<T> where T : Entity, IAggregateRoot
{
    protected readonly InventoryDbContext Context;

    public Repository(InventoryDbContext context)
    {
        Context = context;
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default) =>
        await Context.Set<T>().AddAsync(entity, cancellationToken);

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await Context.Set<T>().ToListAsync(cancellationToken);

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await Context.Set<T>().FindAsync(id, cancellationToken);

    public void MarkDeleted(T entity, CancellationToken cancellationToken = default)
    {
        if (entity is not null)
        {
            var prop = entity.GetType().GetProperty("IsDeleted");
            if (prop is not null && prop.PropertyType == typeof(bool))
            {
                prop.SetValue(entity, true);
                this.Update(entity);
            }
        }
    }

    public void Update(T entity) =>
        Context.Set<T>().Update(entity);

    public void DeletePermanent(T entity) =>
        Context.Set<T>().Remove(entity);

    public async Task IsAnyAsync(CancellationToken cancellationToken = default) =>
        await Context.Set<T>().AnyAsync(cancellationToken);

    public async Task<bool> IsAnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default) =>
        await Context.Set<T>().AnyAsync(predicate, cancellationToken);
}
