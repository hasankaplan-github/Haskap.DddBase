using Haskap.DddBase.Application.Dtos;

namespace Haskap.DddBase.Domain.ExternalServices.ExchangeRateParsers;
public interface IExchangeRateParser
{
    Task<List<ExchangeRateDto>> ParseAsync(bool forceUpdate, CancellationToken cancellationToken = default);
    Task<IEnumerable<AvailableCurrencyOutputDto>> GetAvailableCurrenciesAsync(bool forceUpdate = false, CancellationToken cancellationToken = default);
}
