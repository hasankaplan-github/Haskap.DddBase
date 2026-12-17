namespace Modules.SpecificationCalculator.Domain.TokenAggregate;

public class OrOperatorToken : Token
{
    public OrOperatorToken(int tokenOrder)
    {
        TokenOrder = tokenOrder;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return TokenOrder;
    }
}
