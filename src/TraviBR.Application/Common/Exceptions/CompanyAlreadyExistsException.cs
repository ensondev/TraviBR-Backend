namespace TraviBR.Application.Common.Exceptions;

public class CompanyAlreadyExistsException : Exception
{
    public CompanyAlreadyExistsException()
        : base("El usuario ya pertenece a una empresa.")
    {
    }
}