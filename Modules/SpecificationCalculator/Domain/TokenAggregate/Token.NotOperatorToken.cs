namespace Modules.SpecificationCalculator.Domain.TokenAggregate;

public class NotOperatorToken : Token
{
    public NotOperatorToken(string tokenId, int tokenOrder)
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
