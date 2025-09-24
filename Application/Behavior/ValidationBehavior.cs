using Application.Common;
using FluentValidation;
using MediatR;

namespace Application.Behavior;
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : class
    where TResponse : AppResult
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TRequest>(request);
        var validationResults = await Task.WhenAll(
                _validators.Select(e => e.ValidateAsync(context, cancellationToken))
            );

        var failures = validationResults
            .Where(r => r.Errors.Any())
            .SelectMany(r => r.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}"))
            .ToList();

        if (failures.Any())
        {
            var errorMessage = "Validation failed";

            return (TResponse)AppResult.Failure(errorMessage, failures);
        }

        return await next();
    }
}
