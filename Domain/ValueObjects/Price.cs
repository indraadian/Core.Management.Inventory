using Domain.Abstractions;
using Domain.DomainErrors;
using Domain.Exceptions;

namespace Domain.ValueObjects;

public class Price : ValueObject
{
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = string.Empty;

    public Price() { }
    private Price(decimal amount, string currency)
    {
        if (amount < 0)
            throw new DomainException(PriceError.NegativeAmount());

        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException(PriceError.InvalidCurrency());

        Amount = amount;
        Currency = currency;
    }

    public static Price Create(decimal amount, string currency)
    {
        return new Price(amount, currency);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Amount} {Currency}";
}
