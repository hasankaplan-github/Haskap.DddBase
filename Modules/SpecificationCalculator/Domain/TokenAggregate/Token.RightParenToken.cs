namespace Modules.SpecificationCalculator.Domain.TokenAggregate;

public class RightParenToken : Token
{
    public RightParenToken(string tokenId, int tokenOrder)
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
