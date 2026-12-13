using System.Linq.Expressions;

namespace Haskap.DddBase.Domain.Specifications;

public class TrueSpecification<T> : Specification<T>
{
    public override Expression<Func<T, bool>> ToExpression()
    {
        return x => true;
    }
}
