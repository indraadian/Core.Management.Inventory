using Domain.Abstractions;

namespace Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(DomainError error)
        : base(error.ToString())
    {
        
    }
}
