namespace Modules.SpecificationCalculator.Domain.TokenAggregate;

public class LeftParenToken : Token
{
    public LeftParenToken(int tokenOrder)
    {
        TokenOrder = tokenOrder;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return TokenOrder;
    }
}
