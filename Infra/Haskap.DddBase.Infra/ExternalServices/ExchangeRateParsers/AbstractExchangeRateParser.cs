using Haskap.DddBase.Application.Dtos;
using Haskap.DddBase.Domain.ExternalServices.ExchangeRateParsers;
using Haskap.DddBase.Domain.Shared.Enums;

namespace Haskap.DddBase.Infra.ExternalServices.ExchangeRateParsers;

public abstract class AbstractExchangeRateParser : IExchangeRateParser
{
    public abstract Task<List<ExchangeRateDto>> ParseAsync(bool forceUpdate, CancellationToken cancellationToken = default);

    public virtual async Task<IEnumerable<AvailableCurrencyOutputDto>> GetAvailableCurrenciesAsync(bool forceUpdate = false, CancellationToken cancellationToken = default)
    {
        var exchangeRates = await ParseAsync(forceUpdate, cancellationToken);

        var availableCurrencies = exchangeRates.Select(x => new AvailableCurrencyOutputDto
        {
            Currency = x.BaseCurrency,
            CurrencyName = x.BaseCurrencyName,
            CurrencyEnglishName = x.BaseCurrencyEnglishName
        }).Append(new AvailableCurrencyOutputDto
        {
            Currency = Currency.TRY,
            CurrencyName = "Türk Lirası",
            CurrencyEnglishName = "Turkish Lira"
        }).OrderBy(x => x.Currency.ToString());

        return availableCurrencies;
    }
}
