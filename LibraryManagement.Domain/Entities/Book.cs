namespace LibraryManagement.Domain.Entities;

public class Book
{
    public string Id { get; private set; }
    public string Title { get; private set; }
    public string Author { get; private set; }
    public string ISBN { get; private set; }
    public bool IsAvailable { get; private set; }
    public DateTime? BorrowedDate { get; private set; }
    public DateTime? DueDate { get; private set; }
    public string? BorrowerId { get; private set; }

    public Book(string id, string title, string author, string isbn)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Book ID cannot be empty", nameof(id));
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));
        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("Author cannot be empty", nameof(author));
        if (string.IsNullOrWhiteSpace(isbn))
            throw new ArgumentException("ISBN cannot be empty", nameof(isbn));

        Id = id;
        Title = title;
        Author = author;
        ISBN = isbn;
        IsAvailable = true;
    }

    public void BorrowBook(string borrowerId, DateTime borrowDate, int loanPeriodDays)
    {
        if (!IsAvailable)
            throw new InvalidOperationException("Book is not available for borrowing");
        if (string.IsNullOrWhiteSpace(borrowerId))
            throw new ArgumentException("Borrower ID cannot be empty", nameof(borrowerId));

        IsAvailable = false;
        BorrowerId = borrowerId;
        BorrowedDate = borrowDate;
        DueDate = borrowDate.AddDays(loanPeriodDays);
    }

    public void ReturnBook()
    {
        if (IsAvailable)
            throw new InvalidOperationException("Book is already available");

        IsAvailable = true;
        BorrowerId = null;
        BorrowedDate = null;
        DueDate = null;
    }

    public bool IsOverdue(DateTime currentDate)
    {
        return !IsAvailable && DueDate.HasValue && currentDate > DueDate.Value;
    }
}