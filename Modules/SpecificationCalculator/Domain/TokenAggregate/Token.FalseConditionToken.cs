namespace Modules.SpecificationCalculator.Domain.TokenAggregate;

public class FalseConditionToken : Token, IConditionToken
{
    public bool TokenValue { get; private set; }

    public FalseConditionToken(string tokenId, bool tokenValue, int tokenOrder)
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
