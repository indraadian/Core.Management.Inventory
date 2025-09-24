using Domain.Entities;

namespace Domain.Repositories;
public interface ITenantRepository : IRepository<Tenant>
{
    string GetTenantId();
    string GetTenantConnectionString();
}
