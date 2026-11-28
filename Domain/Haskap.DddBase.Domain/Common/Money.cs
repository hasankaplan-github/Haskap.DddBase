using Haskap.DddBase.Domain.Attributes.AuditHistoryLogAttributes;
using Haskap.DddBase.Domain.Common.Exceptions;
using Haskap.DddBase.Domain.Providers.CurrencyConverters;
using Haskap.DddBase.Domain.Shared.Enums;

namespace Haskap.DddBase.Domain.Common;

//[AddAuditHistoryLog]
public class Money : ValueObject
{
    public Guid Id { get; init; }
    public decimal Value { get; private set; }
    public Currency Currency { get; private set; }

    public static Money Zero => new(0);

    private Money()
    {}

    public Money(decimal value, Currency currency = Currency.TRY)
    {
        Value = value;
        Currency = currency;
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;

        if (Value != 0)
        {
            yield return Currency;
        }
    }

    public override string ToString()
    {
        return $"{Currency.GetSymbol()} {Value.ToString("#,##0.00")}";
    }

    public Money Convert(ICurrencyConverter currencyConverter, Currency toCurrency)
    {
        //if (currencyConverter.GetType() == typeof(PassThroughCurrencyConverter))
        //{
        //    toCurrency = Currency;
        //}

        if (this == Zero)
        {
            return new Money(0, toCurrency);
        }

        var convertedAmount = currencyConverter.Convert(Value, Currency, toCurrency);

        return new Money(convertedAmount, toCurrency);
    }

    public static Money SumUsingCurrencyConverter(ICurrencyConverter currencyConverter, IList<Money> moneys, Currency toCurrency)
    {
        //if (currencyConverter.GetType() == typeof(PassThroughCurrencyConverter))
        //{
        //    toCurrency = Currency._Invalid_;
        //}

        var moneysOtherThanZero = moneys.Where(x => x != Zero).ToList();

        if (moneysOtherThanZero.Count == 0)
        {
            return new Money(0, toCurrency);
        }

        var totalValue = moneysOtherThanZero.Sum(x => currencyConverter.Convert(x.Value, x.Currency, toCurrency));

        return new Money(totalValue, toCurrency);
    }

    public static Money operator +(Money a, Money b)
    {
        if (a == Zero)
        {
            return new Money(b.Value, b.Currency);
        }

        if (b == Zero)
        {
            return new Money(a.Value, a.Currency);
        }

        if (a.Currency != b.Currency)
        {
            throw new MoneyCurrenciesAreMismatchException();
        }

        return new Money(a.Value + b.Value, a.Currency);
    }

    public static Money operator -(Money a, Money b)
    {
        if (a == Zero)
        {
            return new Money(-b.Value, b.Currency);
        }

        if (b == Zero)
        {
            return new Money(a.Value, a.Currency);
        }

        if (a.Currency != b.Currency)
        {
            throw new MoneyCurrenciesAreMismatchException();
        }

        return new Money(a.Value - b.Value, a.Currency);
    }

    public static Money operator *(decimal a, Money b)
    {
        return new Money(a * b.Value, b.Currency);
    }

    public static Money operator *(Money a, decimal b)
    {
        return b * a;
    }

    public static Money operator /(Money a, decimal b)
    {
        return new Money(a.Value / b, a.Currency);
    }

    public static Money operator -(Money a)
    {
        return new Money(-a.Value, a.Currency);
    }

    //public static Money operator --(Money a)
    //{
    //    var val = a.Value - 1;
    //    return new Money(val, a.Currency);
    //}

    //public static Money operator ++(Money a)
    //{
    //    var val = a.Value + 1;
    //    return new Money(val, a.Currency);
    //}
}
