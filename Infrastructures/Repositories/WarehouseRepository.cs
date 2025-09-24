using Domain.Entities;
using Domain.Repositories;
using Infrastructures.Persistence;

namespace Infrastructures.Repositories;
public class WarehouseRepository(InventoryDbContext context) : Repository<Warehouse>(context), IWarehouseRepository
{
}
