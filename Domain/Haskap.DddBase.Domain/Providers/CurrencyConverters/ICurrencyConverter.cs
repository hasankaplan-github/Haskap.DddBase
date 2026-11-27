using Haskap.DddBase.Domain.ExternalServices.ExchangeRateParsers;
using Haskap.DddBase.Domain.Shared.Enums;

namespace Haskap.DddBase.Domain.Providers.CurrencyConverters;

public interface ICurrencyConverter
{
    IExchangeRateParser ExchangeRateParser { get; }
    decimal Convert(decimal fromAmount, Currency fromCurrency, Currency toCurrency);
    //Task<IEnumerable<AvailableCurrencyOutputDto>> GetAvailableCurrenciesAsync(bool forceUpdate = false, CancellationToken cancellationToken = default);
    //Task<IEnumerable<ExchangeRateDto>> GetAllCurrenciesConvertedTo(Currency toCurrency, bool forceUpdate = false);
}