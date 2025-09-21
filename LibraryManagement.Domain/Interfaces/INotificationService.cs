namespace LibraryManagement.Domain.Interfaces;

public interface INotificationService
{
    Task SendOverdueNotificationAsync(string memberEmail, string bookTitle, DateTime dueDate);
    Task SendBorrowConfirmationAsync(string memberEmail, string bookTitle, DateTime dueDate);
    Task SendReturnConfirmationAsync(string memberEmail, string bookTitle);
}