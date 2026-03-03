namespace TaskManager.Api.Services;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

public class DomainValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public DomainValidationException(string message, IDictionary<string, string[]> errors) : base(message)
    {
        Errors = errors;
    }
}
