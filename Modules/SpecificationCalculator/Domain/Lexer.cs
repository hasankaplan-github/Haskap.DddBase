using Haskap.DddBase.Utilities.Guids;
using Modules.SpecificationCalculator.Application.Dtos;
using Modules.SpecificationCalculator.Domain.TokenAggregate;

namespace Modules.SpecificationCalculator.Domain;

public abstract class Lexer
{
    protected abstract Token HandleCustomTokens(ITokenDto inputToken, int tokenOrder);

    public IList<Token> Tokenize(IList<ITokenDto> inputTokens)
    {
        IList<Token> tokens = [];
        var tokenOrder = 0;

        foreach (var inputToken in inputTokens)
        {
            Token token = inputToken.TokenType switch
            {
                nameof(AndOperatorToken) => new AndOperatorToken(tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                nameof(OrOperatorToken) => new OrOperatorToken(tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                nameof(NotOperatorToken) => new NotOperatorToken(tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                nameof(LeftParenToken) => new LeftParenToken(tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                nameof(RightParenToken) => new RightParenToken(tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                nameof(TrueConditionToken) => new TrueConditionToken(inputToken.TokenValue!.Value, tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                nameof(FalseConditionToken) => new FalseConditionToken(inputToken.TokenValue!.Value, tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                _ => HandleCustomTokens(inputToken, tokenOrder++)
            };

            tokens.Add(token);
        }

        return tokens;
    }
}
