using Haskap.DddBase.Domain.Specifications;
using Modules.SpecificationCalculator.Domain.TokenAggregate;

namespace Modules.SpecificationCalculator.Domain;

public abstract class SpecificationParser<TEntity>
{
    public Specification<TEntity> Parse(IList<Token> tokens)
    {
        var specificationStack = new Stack<Specification<TEntity>>();
        var operatorStack = new Stack<Token>();

        foreach (var token in tokens)
        {
            switch (token)
            {
                case NotOperatorToken:
                case AndOperatorToken:
                case OrOperatorToken:
                    while (operatorStack.Count > 0 && ShouldPop(token, operatorStack.Peek()))
                    {
                        ExecuteOperator(operatorStack.Pop(), specificationStack);
                    }
                    operatorStack.Push(token);
                    break;

                case LeftParenToken:
                    operatorStack.Push(token);
                    break;

                case RightParenToken:
                    while (operatorStack.Count > 0 && operatorStack.Peek() is not LeftParenToken)
                    {
                        ExecuteOperator(operatorStack.Pop(), specificationStack);
                    }
                    if (operatorStack.Count == 0) throw new ArgumentException("Mismatched parentheses.");
                    operatorStack.Pop(); // Remove '('
                    break;

                case TrueConditionToken:
                    specificationStack.Push(new TrueSpecification<TEntity>());
                    break;
                case FalseConditionToken:
                    specificationStack.Push(new FalseSpecification<TEntity>());
                    break;
                case IConditionToken:
                    specificationStack.Push(CreateSpecification(token));
                    break;
            }
        }

        while (operatorStack.Count > 0)
        {
            var op = operatorStack.Pop();
            if (op is LeftParenToken || op is RightParenToken)
                throw new ArgumentException("Mismatched parentheses.");
            ExecuteOperator(op, specificationStack);
        }

        if (specificationStack.Count != 1) throw new InvalidOperationException("Invalid expression evaluation.");
        return specificationStack.Pop();
    }

    protected abstract Specification<TEntity> CreateSpecification(Token token);

    private bool ShouldPop(Token currentOp, Token topOfOperatorStack)
    {
        if (topOfOperatorStack is LeftParenToken) return false;
        return GetPrecedence(topOfOperatorStack) >= GetPrecedence(currentOp);
    }

    private int GetPrecedence(Token token)
    {
        return token switch
        {
            NotOperatorToken => 3,
            AndOperatorToken => 2,
            OrOperatorToken => 1,
            _ => 0
        };
    }

    private void ExecuteOperator(Token op, Stack<Specification<TEntity>> specificationStack)
    {
        if (op is NotOperatorToken)
        {
            if (specificationStack.Count < 1) throw new InvalidOperationException("Invalid elements for NOT operator.");
            specificationStack.Push(new NotSpecification<TEntity>(specificationStack.Pop()));
        }
        else if (op is AndOperatorToken || op is OrOperatorToken)
        {
            if (specificationStack.Count < 2) throw new InvalidOperationException($"Invalid elements for logical {op.GetType().Name}.");
            var right = specificationStack.Pop();
            var left = specificationStack.Pop();

            if (op is AndOperatorToken) specificationStack.Push(new AndSpecification<TEntity>(left, right));
            else specificationStack.Push(new OrSpecification<TEntity>(left, right));
        }
    }
}
