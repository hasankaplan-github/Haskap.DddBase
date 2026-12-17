namespace Modules.SpecificationCalculator.Domain.TokenAggregate;

public class FalseConditionToken : Token, IConditionToken
{
    public bool TokenValue { get; private set; }

    public FalseConditionToken(bool tokenValue, int tokenOrder)
    {
        TokenValue = tokenValue;
        TokenOrder = tokenOrder;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return TokenOrder;
        yield return TokenValue;
    }
}
