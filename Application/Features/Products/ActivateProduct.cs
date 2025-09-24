using Application.Common;
using Application.ErrorTypes;
using Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Products;
public static class ActivateProduct
{
    public sealed record Command(Guid Id):IRequest<AppResult>;

    //public sealed class Handler(IUnitOfWork uow) : IRequestHandler<Command, AppResult>
    //{
    //    public async Task<AppResult> Handle(Command request, CancellationToken cancellationToken)
    //    {
    //        try
    //        {

    //        }
    //        catch (Exception ex)
    //        {
    //            return ProductErrorType.ErrorOccurate;
    //        }
    //    }
    //}
}
