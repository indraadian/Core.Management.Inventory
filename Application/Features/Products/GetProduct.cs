using Application.Common;
using Application.ErrorTypes;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Products;
public static class GetProduct
{
    public sealed record Query(Guid Id) : IRequest<AppResult>;

    public sealed class Handler(IUnitOfWork uow) : IRequestHandler<Query, AppResult>
    {
        public async Task<AppResult> Handle(Query request, CancellationToken cancellationToken)
        {
            try
            {
                var product = await uow.Products.GetByIdAsync(request.Id, cancellationToken);
                if (product is null)
                    return ProductErrorType.NotFound;

                return AppResult<Product>.Success(product);
            }
            catch (Exception ex)
            {
                return ProductErrorType.ErrorOccurate;
            }
        }
    }
}
