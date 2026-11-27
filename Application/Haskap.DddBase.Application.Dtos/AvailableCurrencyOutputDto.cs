using Haskap.DddBase.Domain.Shared.Enums;

namespace Haskap.DddBase.Application.Dtos;
public class AvailableCurrencyOutputDto
{
    public Currency Currency { get; set; }
    public string? CurrencyName { get; set; }
    public string? CurrencyEnglishName { get; set; }

    public override string ToString()
    {
        return Currency.ToString() +
            (!string.IsNullOrWhiteSpace(CurrencyName) ? " - " + CurrencyName : string.Empty) +
            (!string.IsNullOrWhiteSpace(CurrencyEnglishName) ? " - " + CurrencyEnglishName : string.Empty);

    }
}
