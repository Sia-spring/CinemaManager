namespace CinemaManager.Exceptions;

// Собственное исключение для ошибок чтения/записи файла
public class DataStorageException : Exception
{
    public DataStorageException(string message, Exception? inner = null) : base(message, inner) { }
}