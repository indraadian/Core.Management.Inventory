using Domain.Entities;
using Domain.Repositories;
using Infrastructures.Persistence;

namespace Infrastructures.Repositories;
public class TenantRepository(
    SystemDbContext sysContext)
    : SystemRepository<Tenant>(sysContext), ITenantRepository
{
    public string GetTenantConnectionString()
        => SystemContext.Tenants.FirstOrDefault()?.ConnectionString ?? string.Empty;

    public string GetTenantId()
        => SystemContext.Tenants.FirstOrDefault()?.Id.ToString() ?? string.Empty;
}
