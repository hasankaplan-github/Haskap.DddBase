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
        return Value.ToString("C", Currency.GetCultureInfo());

        //return $"{Currency.GetSymbol()} {Value.ToString("#,##0.00")}";
    }

    public Money Convert(ICurrencyConverter currencyConverter, Currency toCurrency)
    {
        var convertedAmount = currencyConverter.Convert(Value, Currency, toCurrency);

        return new Money(convertedAmount, toCurrency);
    }

    public static Money SumUsingCurrencyConverter(ICurrencyConverter currencyConverter, IList<Money> moneys, Currency toCurrency)
    {
        var totalValue = moneys.Sum(x => currencyConverter.Convert(x.Value, x.Currency, toCurrency));

        return new Money(totalValue, toCurrency);
    }

    public Money[] Allocate(int targets)
    {
        if (targets <= 0) throw new ArgumentException("Targets must be greater than zero.", nameof(targets));

        int[] ratios = Enumerable.Repeat(1, targets).ToArray();
        return Allocate(ratios);
    }

    public Money[] Allocate(int[] ratios)
    {
        if (ratios == null || ratios.Length == 0)
            throw new ArgumentException("Ratios cannot be empty.", nameof(ratios));

        long totalRatio = ratios.Sum();
        decimal remainder = Value;
        Money[] results = new Money[ratios.Length];

        var currencyDecimalDigits = Currency.GetDecimalDigits();

        // First pass: Allocate floor shares
        for (int i = 0; i < ratios.Length; i++)
        {
            decimal share = decimal.Round(Value * ratios[i] / totalRatio, currencyDecimalDigits, MidpointRounding.ToZero);
            results[i] = new Money(share, Currency);
            remainder -= share;
        }

        // Second pass: Distribute the remaining pennies (1 cent at a time) to the highest ratios
        // To keep it simple and deterministic, we distribute left-to-right until remainder is 0
        int index = 0;
        var smallestUnit = 1m / (decimal)Math.Pow(10, currencyDecimalDigits);
        while (remainder > 0)
        {
            results[index].Value = results[index].Value + smallestUnit;
            remainder -= smallestUnit;
            index = (index + 1) % ratios.Length;
        }

        return results;
    }

    private static void EnsureSameCurrency(Money a, Money b)
    {
        if (a == Zero)
        {
            return;
        }

        if (b == Zero)
        {
            return;
        }

        if (a.Currency != b.Currency)
        {
            throw new MoneyCurrenciesAreMismatchException();
        }
    }

    public static Money operator +(Money a, Money b)
    {
        EnsureSameCurrency(a, b);

        return new Money(a.Value + b.Value, a == Zero ? b.Currency : a.Currency);
    }

    public static Money operator -(Money a, Money b)
    {
        EnsureSameCurrency(a, b);

        return new Money(a.Value - b.Value, a == Zero ? b.Currency : a.Currency);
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

    public static bool operator >(Money a, Money b)
    {
        EnsureSameCurrency(a, b);

        return a.Value > b.Value;
    }

    public static bool operator <(Money a, Money b)
    {
        EnsureSameCurrency(a, b);

        return a.Value < b.Value;
    }

    public static bool operator >=(Money a, Money b)
    {
        EnsureSameCurrency(a, b);
        
        return a.Value >= b.Value;
    }
    public static bool operator <=(Money a, Money b)
    {
        EnsureSameCurrency(a, b);
        
        return a.Value <= b.Value;
    }
}
