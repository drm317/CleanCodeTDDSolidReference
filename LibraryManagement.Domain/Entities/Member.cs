namespace LibraryManagement.Domain.Entities;

public class Member
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public DateTime MembershipDate { get; private set; }
    public List<string> BorrowedBookIds { get; private set; }
    public int MaxBooksAllowed { get; private set; }

    public Member(string id, string name, string email, int maxBooksAllowed = 3)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Member ID cannot be empty", nameof(id));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty", nameof(name));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty", nameof(email));
        if (maxBooksAllowed <= 0)
            throw new ArgumentException("Max books allowed must be positive", nameof(maxBooksAllowed));

        Id = id;
        Name = name;
        Email = email;
        MembershipDate = DateTime.UtcNow;
        BorrowedBookIds = new List<string>();
        MaxBooksAllowed = maxBooksAllowed;
    }

    public bool CanBorrowMoreBooks()
    {
        return BorrowedBookIds.Count < MaxBooksAllowed;
    }

    public void BorrowBook(string bookId)
    {
        if (!CanBorrowMoreBooks())
            throw new InvalidOperationException($"Member has reached maximum limit of {MaxBooksAllowed} books");
        if (BorrowedBookIds.Contains(bookId))
            throw new InvalidOperationException("Member has already borrowed this book");

        BorrowedBookIds.Add(bookId);
    }

    public void ReturnBook(string bookId)
    {
        if (!BorrowedBookIds.Contains(bookId))
            throw new InvalidOperationException("Member has not borrowed this book");

        BorrowedBookIds.Remove(bookId);
    }
}