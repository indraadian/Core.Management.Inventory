namespace Domain.Abstractions;

public abstract class AuditableEntity : AggregateRoot
{
    public DateTime CreatedDate { get; protected set; }
    public DateTime UpdatedDate { get; protected set; }

    public string CreatedBy { get; protected set; } = string.Empty;
    public string UpdatedBy { get; protected set; } = string.Empty;

    public bool IsDeleted { get; protected set; } = false;

    public void MarkAsDeleted(string? user = null)
    {
        IsDeleted = true;
        this.SetUpdated(user);
    }

    public void SetUpdated(string? user = null)
    {
        UpdatedDate = DateTime.UtcNow;
        UpdatedBy = user ?? string.Empty;
    }

    public void SetCreated(string? user = null)
    {
        CreatedDate = DateTime.UtcNow;
        CreatedBy = user ?? string.Empty;
        this.SetUpdated(user);
    }
}
