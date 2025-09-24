using Application.Common;
using Domain.Entities;

namespace Application.ErrorTypes;
internal class ProductErrorType : AppErrorType<Product>
{
    public static AppError ItemNotFound = new AppError($"{nameof(Product)}.{nameof(Item)}", "item is empty");
}
