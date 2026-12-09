using System.Linq.Expressions;

namespace Haskap.DddBase.Domain.Specifications
{
    public abstract class Specification<TEntity>
    {
        public abstract Expression<Func<TEntity, bool>> ToExpression();

        public virtual bool IsSatisfiedBy(TEntity entity)
        {
            return ToExpression().Compile()(entity);
        }

        public static implicit operator Expression<Func<TEntity, bool>>(Specification<TEntity> specification)
        {
            return specification.ToExpression();
        }
    }
}
