namespace Modules.SpecificationCalculator.Application.Dtos;

public interface ITokenDto
{
    string TokenType { get; set; }
    string TokenId { get; set; }
    bool? TokenValue { get; set; }
}
