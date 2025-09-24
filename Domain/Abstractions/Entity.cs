namespace Domain.Abstractions;

public interface IEntity
{
    Guid Id { get; }
}

public abstract class Entity : IEntity
{
    public Guid Id { get; protected set; }

    protected Entity()
    {
        Id = Guid.NewGuid();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Entity other)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Id == other.Id && Id != Guid.Empty;
    }

    public override int GetHashCode()
    {
        return this.Id.GetHashCode();
    }
}
