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
                nameof(AndOperatorToken) => new AndOperatorToken(inputToken.TokenId, tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                nameof(OrOperatorToken) => new OrOperatorToken(inputToken.TokenId, tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                nameof(NotOperatorToken) => new NotOperatorToken(inputToken.TokenId, tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                nameof(LeftParenToken) => new LeftParenToken(inputToken.TokenId, tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                nameof(RightParenToken) => new RightParenToken(inputToken.TokenId, tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                nameof(TrueConditionToken) => new TrueConditionToken(inputToken.TokenId, inputToken.TokenValue!.Value, tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                nameof(FalseConditionToken) => new FalseConditionToken(inputToken.TokenId, inputToken.TokenValue!.Value, tokenOrder++) { Id = GuidGenerator.CreateSimpleGuid() },
                _ => HandleCustomTokens(inputToken, tokenOrder++)
            };

            tokens.Add(token);
        }

        return tokens;
    }
}
