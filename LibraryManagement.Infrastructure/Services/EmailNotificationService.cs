using LibraryManagement.Domain.Interfaces;

namespace LibraryManagement.Infrastructure.Services;

public class EmailNotificationService : INotificationService
{
    public Task SendOverdueNotificationAsync(string memberEmail, string bookTitle, DateTime dueDate)
    {
        Console.WriteLine($"EMAIL: Overdue book notification sent to {memberEmail}");
        Console.WriteLine($"Book: {bookTitle} was due on {dueDate:yyyy-MM-dd}");
        return Task.CompletedTask;
    }

    public Task SendBorrowConfirmationAsync(string memberEmail, string bookTitle, DateTime dueDate)
    {
        Console.WriteLine($"EMAIL: Borrow confirmation sent to {memberEmail}");
        Console.WriteLine($"Book: {bookTitle} is due on {dueDate:yyyy-MM-dd}");
        return Task.CompletedTask;
    }

    public Task SendReturnConfirmationAsync(string memberEmail, string bookTitle)
    {
        Console.WriteLine($"EMAIL: Return confirmation sent to {memberEmail}");
        Console.WriteLine($"Book: {bookTitle} has been successfully returned");
        return Task.CompletedTask;
    }
}