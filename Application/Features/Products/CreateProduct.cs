using Application.Common;
using Application.ErrorTypes;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Products;

public static class CreateProduct
{
    public sealed record Command(
        string Name,
        string Description,
        decimal Price,
        string Currency,
        int Stock) : IRequest<AppResult>;

    public sealed class Handler(
        IUnitOfWork uow) : IRequestHandler<Command, AppResult>
    {
        public async Task<AppResult> Handle(Command request, CancellationToken cancellationToken)
        {
            try
            {
                var product = Product.Create(
                    request.Name,
                    request.Description,
                    request.Price,
                    request.Currency,
                    request.Stock,
                    true);

                await uow.Products.AddAsync(product, cancellationToken);
                await uow.SaveChangesAsync(cancellationToken);

                return AppResult.Success();
            }
            catch (Exception ex)
            {
                return ProductErrorType.ErrorOccurate;
            }
        }
    }
}
