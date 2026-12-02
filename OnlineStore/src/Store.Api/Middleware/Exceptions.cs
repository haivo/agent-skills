namespace Store.Api.Middleware
{
    public class NotFoundExceptions(string message) : Exception(message);

    public class ConflictExceptions(string message) : Exception(message);
}
