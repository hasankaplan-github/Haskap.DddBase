using Haskap.DddBase.Domain.Shared.Enums;

namespace Haskap.DddBase.Application.Dtos;
public class ExchangeRateDto
{
    public Currency BaseCurrency { get; set; }
    public Currency ToCurrency { get; set; }
    public string? BaseCurrencyName { get; set; } = null;
    public decimal BuyRate { get; set; }
    public decimal SellRate { get; set; }
    public string? BaseCurrencyEnglishName { get; set; } = null;

    public override string ToString()
    {
        return BaseCurrency.ToString() +
            (!string.IsNullOrWhiteSpace(BaseCurrencyName) ? " - " + BaseCurrencyName : string.Empty) +
            (!string.IsNullOrWhiteSpace(BaseCurrencyEnglishName) ? " - " + BaseCurrencyEnglishName : string.Empty);
    }
}
