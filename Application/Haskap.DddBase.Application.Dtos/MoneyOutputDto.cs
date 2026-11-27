using Haskap.DddBase.Domain.Shared.Enums;

namespace Haskap.DddBase.Application.Dtos;
public class MoneyOutputDto
{
    public decimal Value { get; set; }
    public Currency Currency { get; set; }
    public string StringRepresentation { get; set; }
}
