using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Tests.Domain.Entities;

public class BookTests
{
    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateBook()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");

        Assert.Equal("1", book.Id);
        Assert.Equal("Clean Code", book.Title);
        Assert.Equal("Robert Martin", book.Author);
        Assert.Equal("123-456", book.ISBN);
        Assert.True(book.IsAvailable);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WithInvalidId_ShouldThrowArgumentException(string invalidId)
    {
        Assert.Throws<ArgumentException>(() => 
            new Book(invalidId, "Title", "Author", "ISBN"));
    }

    [Fact]
    public void BorrowBook_WhenAvailable_ShouldSetBookAsUnavailable()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");
        var borrowDate = DateTime.UtcNow;

        book.BorrowBook("member1", borrowDate, 14);

        Assert.False(book.IsAvailable);
        Assert.Equal("member1", book.BorrowerId);
        Assert.Equal(borrowDate, book.BorrowedDate);
        Assert.Equal(borrowDate.AddDays(14), book.DueDate);
    }

    [Fact]
    public void BorrowBook_WhenNotAvailable_ShouldThrowInvalidOperationException()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");
        book.BorrowBook("member1", DateTime.UtcNow, 14);

        Assert.Throws<InvalidOperationException>(() => 
            book.BorrowBook("member2", DateTime.UtcNow, 14));
    }

    [Fact]
    public void ReturnBook_WhenBorrowed_ShouldSetBookAsAvailable()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");
        book.BorrowBook("member1", DateTime.UtcNow, 14);

        book.ReturnBook();

        Assert.True(book.IsAvailable);
        Assert.Null(book.BorrowerId);
        Assert.Null(book.BorrowedDate);
        Assert.Null(book.DueDate);
    }

    [Fact]
    public void ReturnBook_WhenAlreadyAvailable_ShouldThrowInvalidOperationException()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");

        Assert.Throws<InvalidOperationException>(() => book.ReturnBook());
    }

    [Fact]
    public void IsOverdue_WhenPastDueDate_ShouldReturnTrue()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");
        var borrowDate = DateTime.UtcNow.AddDays(-20);
        book.BorrowBook("member1", borrowDate, 14);

        var result = book.IsOverdue(DateTime.UtcNow);

        Assert.True(result);
    }

    [Fact]
    public void IsOverdue_WhenNotPastDueDate_ShouldReturnFalse()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");
        var borrowDate = DateTime.UtcNow.AddDays(-5);
        book.BorrowBook("member1", borrowDate, 14);

        var result = book.IsOverdue(DateTime.UtcNow);

        Assert.False(result);
    }

    [Fact]
    public void IsOverdue_WhenBookIsAvailable_ShouldReturnFalse()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");

        var result = book.IsOverdue(DateTime.UtcNow);

        Assert.False(result);
    }
}