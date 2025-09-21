namespace LibraryManagement.Domain.Interfaces;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}