using Application.Common;
using Application.ErrorTypes;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Products;
public static class UpdateProductStock
{
    public sealed record Command(Request Model) : IRequest<AppResult>;

    public sealed class Handler(IUnitOfWork uow) : IRequestHandler<Command, AppResult>
    {
        public async Task<AppResult> Handle(Command request, CancellationToken cancellationToken)
        {
            try
            {
                if (!await uow.Products.IsAnyAsync(e => e.Id == request.Model.ProductId, cancellationToken))
                    return ProductErrorType.NotFound;

                var items = await uow.Items
                    .GetItemByProductIdAsync(request.Model.ProductId, cancellationToken);

                foreach (var item in items)
                {
                    var inventories = await uow.Inventories.GetInventoryByItemIdAsync(item.Id);
                    var model = request.Model.Items.Where(i => i.ItemId == item.Id).FirstOrDefault();
                    if (model is null)
                        continue;

                    foreach (var inventory in inventories)
                    {
                        inventory.UpdateQuantity(model!.Stock);
                    }
                }

                await uow.SaveChangesAsync(cancellationToken);
                return AppResult.Success();
            }
            catch (Exception ex)
            {
                return ProductErrorType.ErrorOccurate;
            }
        }
    }

    public sealed class Request
    {
        public Guid ProductId { get; set; }
        public List<RequestItem> Items { get; set; } = [];
    }

    public sealed class RequestItem
    {
        public Guid ItemId { get; set; }
        public int Stock { get; set; }
    }

}
