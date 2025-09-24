using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructures.Persistence;
public class SystemDbContext : DbContext
{
    public SystemDbContext(DbContextOptions<SystemDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants { get; set; }
}
