using Haskap.DddBase.Domain;

namespace Modules.SpecificationCalculator.Domain.TokenAggregate;

public abstract class Token : ValueObject
{
    public Guid Id { get; set; }
    public string TokenId { get; protected set; }
    public int TokenOrder { get; protected set; }
}
