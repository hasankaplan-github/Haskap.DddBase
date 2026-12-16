using Modules.SpecificationCalculator.Application.Dtos;
using Modules.SpecificationCalculator.Domain.TokenAggregate;

namespace Modules.SpecificationCalculator.Domain;

public interface ILexer
{
    IList<Token> Tokenize(IList<ITokenDto> inputTokens);
}
