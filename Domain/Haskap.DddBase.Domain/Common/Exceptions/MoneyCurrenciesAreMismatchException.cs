using System.Net;

namespace Haskap.DddBase.Domain.Common.Exceptions;
public class MoneyCurrenciesAreMismatchException : DomainException
{
    public MoneyCurrenciesAreMismatchException()
        : base(HttpStatusCode.BadRequest)
    {

    }
}
