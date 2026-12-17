namespace Modules.SpecificationCalculator.Application.Dtos;

public interface ITokenDto
{
    string TokenType { get; set; }
    bool? TokenValue { get; set; }
}
