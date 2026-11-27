using Haskap.DddBase.Domain.Shared.Enums;

namespace Haskap.DddBase.Application.Dtos;

public class MoneyInputDto
{
    public decimal Value { get; set; }
    public Currency Currency { get; set; }
}