using Application.Common;
using Application.ErrorTypes;
using Domain.Entities;
using Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace Application.Features.Warehouses;
public static class AddWarehouse
{
    public sealed record Command(Request Request)
        : IRequest<AppResult>;

    public sealed class Handler(IUnitOfWork uow)
        : IRequestHandler<Command, AppResult>
    {
        public async Task<AppResult> Handle(Command command, CancellationToken cancellationToken)
        {
            try
            {
                var validator = new Validator();
                var validationResult = validator.Validate(command);
                if (!validationResult.IsValid)
                {
                    return AppResult.Failure(validationResult.Errors.ToString());
                }

                var warehouse = new Warehouse(command.Request.Name, command.Request.Code);
                await uow.Warehouses.AddAsync(warehouse, cancellationToken);
                await uow.SaveChangesAsync();
                return AppResult.Success();
            }
            catch (Exception ex)
            {
                return WarehouseErrorType.ErrorOccurate;
            }
            
        }
    }

    public sealed class Request
    {
        public string Code { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
    }

    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(e => e.Request.Name)
                .NotEmpty()
                .NotNull()
                .MaximumLength(200);

            RuleFor(e => e.Request.Code)
                .NotEmpty()
                .NotNull()
                .MaximumLength(200);
        }
    }
}
