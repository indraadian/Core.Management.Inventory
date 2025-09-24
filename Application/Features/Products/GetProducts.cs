using Application.Common;
using Application.ErrorTypes;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Products;
public static class GetProducts
{
    public sealed record Query() : IRequest<AppResult>;

    public sealed class Handler(IUnitOfWork uow) : IRequestHandler<Query, AppResult>
    {
        public async Task<AppResult> Handle(Query request, CancellationToken cancellationToken)
        {
            try
            {
                var products = await uow.Products.GetAllAsync(cancellationToken);
                return AppResult<IReadOnlyList<Product>>.Success(products);
            }
            catch (Exception ex)
            {
                return ProductErrorType.ErrorOccurate;
            }
        }
    }
}
