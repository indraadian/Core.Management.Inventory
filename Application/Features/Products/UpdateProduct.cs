using Application.Common;
using Application.ErrorTypes;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Products;
public static class UpdateProduct
{
    public sealed record Command(
        Guid Id,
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
                var product = await uow.Products.GetByIdAsync(request.Id);
                if (product == null)
                {
                    return ProductErrorType.NotFound;
                }
                return AppResult<Product>.Success(product);

            }
            catch (Exception ex)
            {
                return ProductErrorType.ErrorOccurate;
            }
        }
    }
}
