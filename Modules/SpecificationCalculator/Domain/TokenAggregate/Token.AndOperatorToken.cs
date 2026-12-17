namespace Modules.SpecificationCalculator.Domain.TokenAggregate;

public class AndOperatorToken : Token
{
    public AndOperatorToken(int tokenOrder)
    {
        TokenOrder = tokenOrder;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return TokenOrder;
    }
}
