using Domain.Abstractions;

namespace Domain.Entities;
public class Tenant : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string ConnectionString { get; private set; } = string.Empty;

    public Tenant()
    {
        
    }
}
