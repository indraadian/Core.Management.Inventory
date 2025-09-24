namespace Domain.Abstractions;

public abstract class DomainError
{
    public string? EntityName { get; }
    public string PropertyName { get; }
    public string Message { get; }

    protected DomainError(string? EntityType, string propertyName, string message)
    {
        EntityName = EntityType;
        PropertyName = propertyName;
        Message = message;
    }

    public override string ToString() => $"{EntityName ?? "Entity"}.{PropertyName}: {Message}";
}
