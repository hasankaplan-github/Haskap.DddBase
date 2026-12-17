namespace Modules.SpecificationCalculator.Domain.TokenAggregate;

public class RightParenToken : Token
{
    public RightParenToken(int tokenOrder)
    {
        TokenOrder = tokenOrder;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return TokenOrder;
    }
}
