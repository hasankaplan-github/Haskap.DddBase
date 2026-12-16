namespace Modules.SpecificationCalculator.Domain.TokenAggregate;

public class TrueConditionToken : Token, IConditionToken
{
    public bool TokenValue { get; private set; }

    public TrueConditionToken(string tokenId, bool tokenValue, int tokenOrder)
    {
        TokenId = tokenId;
        TokenValue = tokenValue;
        TokenOrder = tokenOrder;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return TokenId;
        yield return TokenOrder;
        yield return TokenValue;
    }
}
