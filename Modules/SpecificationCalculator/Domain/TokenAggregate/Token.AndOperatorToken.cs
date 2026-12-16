namespace Modules.SpecificationCalculator.Domain.TokenAggregate;

public class AndOperatorToken : Token
{
    public AndOperatorToken(string tokenId, int tokenOrder)
    {
        TokenId = tokenId;
        TokenOrder = tokenOrder;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return TokenId;
        yield return TokenOrder;
    }
}
