using Haskap.DddBase.Domain.Shared.Enums;

namespace Haskap.DddBase.Application.Dtos;
public class MoneyOutputDto
{
    public Guid Id { get; set; }
    public decimal Value { get; set; }
    public Currency Currency { get; set; }
    public string StringRepresentation { get; set; }
}
