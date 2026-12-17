namespace Modules.SpecificationCalculator.Domain.TokenAggregate;

public class NotOperatorToken : Token
{
    public NotOperatorToken(int tokenOrder)
    {
        TokenOrder = tokenOrder;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return TokenOrder;
    }
}
