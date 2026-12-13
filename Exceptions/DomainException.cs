namespace CinemaManager.Exceptions;

// Собственное исключение для ошибок, связанных с бизнес-правилами
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}