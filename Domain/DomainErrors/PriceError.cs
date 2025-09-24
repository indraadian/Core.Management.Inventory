using Domain.Abstractions;
using Domain.ValueObjects;
using Domain.ValueTypes;

namespace Domain.DomainErrors;

public class PriceError : DomainError
{
    private const string EntityType = nameof(Price);

    public PriceError(string propertyName, string message)
        : base(EntityType, propertyName, message)
    {
    }

    public static PriceError NegativeAmount() =>
        new(nameof(Price.Amount), PriceErrorMessage.NegativeAmount);

    public static PriceError InvalidCurrency() =>
        new(nameof(Price.Currency), PriceErrorMessage.InvalidCurrency);
}
