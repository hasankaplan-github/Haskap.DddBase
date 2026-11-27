using Haskap.DddBase.Application.Dtos;
using Haskap.DddBase.Domain.Shared.Enums;
using Haskap.DddBase.Infra.ExternalServices.ExchangeRateParsers;

namespace Haskap.DddBase.Domain.ExternalServices.ExchangeRateParsers;
public class EmptyExchangeRateParser : AbstractExchangeRateParser
{
    public override async Task<IEnumerable<AvailableCurrencyOutputDto>> GetAvailableCurrenciesAsync(bool forceUpdate = false, CancellationToken cancellationToken = default)
    {
        return Enum.GetValues<Currency>()
            .Where(x => x != Currency._Invalid_)
            .OrderBy(x => x.ToString())
            .Select(x => new AvailableCurrencyOutputDto
            {
                Currency = x
            });
    }

    public override async Task<List<ExchangeRateDto>> ParseAsync(bool forceUpdate, CancellationToken cancellationToken = default)
    {
        return (await GetAvailableCurrenciesAsync(forceUpdate, cancellationToken))
            .Select(x => new ExchangeRateDto
            {
                BaseCurrency = x.Currency,
                ToCurrency = Currency.TRY,
                BuyRate = 1,
                SellRate = 1
            }).ToList();
    }
}
