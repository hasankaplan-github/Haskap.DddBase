using Haskap.DddBase.Domain.ExternalServices.ExchangeRateParsers;
using Haskap.DddBase.Domain.Providers.CurrencyConverters;
using Haskap.DddBase.Domain.Shared.Enums;

namespace Haskap.DddBase.Infra.Providers.CurrencyConverters;
public abstract class AbstractCurrencyConverter : ICurrencyConverter
{
    public IExchangeRateParser ExchangeRateParser { get; }

    protected AbstractCurrencyConverter(IExchangeRateParser exchangeRateParser)
    {
        ExchangeRateParser = exchangeRateParser;
    }

    public virtual decimal Convert(decimal fromAmount, Currency fromCurrency, Currency toCurrency)
    {
        if (fromCurrency == toCurrency)
        {
            return fromAmount;
        }

        var exchangeRates = ExchangeRateParser.ParseAsync(forceUpdate: false).GetAwaiter().GetResult();

        decimal toAmount = 0;

        if (fromCurrency == Currency.TRY)
        {
            var toExchangeRate = exchangeRates.Where(x => x.BaseCurrency == toCurrency).FirstOrDefault();

            if (toExchangeRate is null)
            {
                throw new NotSupportedException("Dönüşüm yapılacak para birimi bulunamadı!");
            }

            toAmount = fromAmount / toExchangeRate.SellRate;
        }
        else if (toCurrency == Currency.TRY)
        {
            var fromExchangeRate = exchangeRates.Where(x => x.BaseCurrency == fromCurrency).FirstOrDefault();

            if (fromExchangeRate is null)
            {
                throw new NotSupportedException("Dönüşüm yapılacak para birimi bulunamadı!");
            }

            toAmount = fromAmount * fromExchangeRate.SellRate;
        }
        else
        {
            var fromExchangeRate = exchangeRates.Where(x => x.BaseCurrency == fromCurrency).FirstOrDefault();
            var toExchangeRate = exchangeRates.Where(x => x.BaseCurrency == toCurrency).FirstOrDefault();

            if (toExchangeRate is null || fromExchangeRate is null)
            {
                throw new NotSupportedException("Dönüşüm yapılacak para birimi bulunamadı!");
            }

            toAmount = fromAmount * fromExchangeRate.SellRate / toExchangeRate.SellRate;
        }

        return toAmount;
    }

    //public virtual async Task<IEnumerable<AvailableCurrencyOutputDto>> GetAvailableCurrenciesAsync(bool forceUpdate = false, CancellationToken cancellationToken = default)
    //{
    //    var exchangeRates = await ExchangeRateParser!.ParseAsync(forceUpdate, cancellationToken);

    //    var availableCurrencies = exchangeRates.Select(x => new AvailableCurrencyOutputDto
    //    {
    //        Currency = x.BaseCurrency,
    //        CurrencyName = x.BaseCurrencyName,
    //        CurrencyEnglishName = x.BaseCurrencyEnglishName
    //    }).Append(new AvailableCurrencyOutputDto
    //    {
    //        Currency = Currency.TRY,
    //        CurrencyName = "Türk Lirası",
    //        CurrencyEnglishName = "Turkish Lira"
    //    }).OrderBy(x => x.Currency.ToString());

    //    return availableCurrencies;
    //}

    //public virtual async Task<IEnumerable<ExchangeRateDto>> GetAllCurrenciesConvertedTo(Currency toCurrency, bool forceUpdate = false)
    //{
    //    var availableCurrencies = await GetAvailableCurrenciesAsync(forceUpdate);

    //    var convertedExchangeRates = availableCurrencies.Select(x =>
    //    {
    //        var convertedValue = decimal.Round(Convert(1, x.Currency, toCurrency), 4);

    //        return new ExchangeRateDto
    //        {
    //            BaseCurrency = x.Currency,
    //            ToCurrency = toCurrency,
    //            BaseCurrencyEnglishName = x.CurrencyEnglishName,
    //            BaseCurrencyName = x.CurrencyName,
    //            BuyRate = convertedValue,
    //            SellRate = convertedValue
    //        };
    //    });

    //    return convertedExchangeRates;
    //}
}
