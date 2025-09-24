using Domain.Entities;
using Domain.Repositories;
using Infrastructures.Persistence;

namespace Infrastructures.Repositories;
public class ProductRepository(InventoryDbContext context) : Repository<Product>(context), IProductRepository
{
}
