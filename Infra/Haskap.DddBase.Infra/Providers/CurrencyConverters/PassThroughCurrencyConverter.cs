using Haskap.DddBase.Domain.ExternalServices.ExchangeRateParsers;
using Haskap.DddBase.Domain.Shared.Enums;
using Haskap.DddBase.Infra.Providers.CurrencyConverters;

namespace Haskap.DddBase.Domain.Providers.CurrencyConverters;
public class PassThroughCurrencyConverter : AbstractCurrencyConverter
{
    public PassThroughCurrencyConverter()
        : base(new EmptyExchangeRateParser())
    {
    }

    public override decimal Convert(decimal fromAmount, Currency fromCurrency, Currency toCurrency)
    {
        return fromAmount;
    }

    //public override async Task<IEnumerable<ExchangeRateDto>> GetAllCurrenciesConvertedTo(Currency toCurrency, bool forceUpdate = false)
    //{
    //    return Enum.GetValues<Currency>()
    //        .Where(x => x != Currency._Invalid_)
    //        .OrderBy(x => x.ToString())
    //        .Select(x => new ExchangeRateDto
    //        {
    //            BaseCurrency = x,
    //            ToCurrency = toCurrency,
    //            BuyRate = 1,
    //            SellRate = 1
    //        });
    //}

    //public override async Task<IEnumerable<AvailableCurrencyOutputDto>> GetAvailableCurrenciesAsync(bool forceUpdate = false, CancellationToken cancellationToken = default)
    //{
    //    return Enum.GetValues<Currency>()
    //        .Where(x => x != Currency._Invalid_)
    //        .OrderBy(x => x.ToString())
    //        .Select(x => new AvailableCurrencyOutputDto
    //        {
    //            Currency = x
    //        });
    //}
}
