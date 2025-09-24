using Application.Common;
using Application.ErrorTypes;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Products;
public static class DeleteProduct
{
    public sealed record Command(Guid Id): IRequest<AppResult>;

    public sealed class Handler(
        IUnitOfWork uow): IRequestHandler<Command, AppResult>
    {
        public async Task<AppResult> Handle(Command request, CancellationToken cancellationToken)
        {
            try
            {
                var product = await uow.Products.GetByIdAsync(request.Id, cancellationToken);
                if (product is null)
                    return ProductErrorType.NotFound;

                product.MarkAsDeleted();
                await uow.SaveChangesAsync();

                return AppResult.Success();
            }
            catch (Exception ex)
            {
                return ProductErrorType.ErrorOccurate;
            }
        }
    }
}
