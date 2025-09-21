using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Tests.Domain.Entities;

public class MemberTests
{
    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateMember()
    {
        var member = new Member("1", "John Doe", "john@example.com");

        Assert.Equal("1", member.Id);
        Assert.Equal("John Doe", member.Name);
        Assert.Equal("john@example.com", member.Email);
        Assert.Equal(3, member.MaxBooksAllowed);
        Assert.Empty(member.BorrowedBookIds);
    }

    [Fact]
    public void Constructor_WithCustomMaxBooks_ShouldSetCorrectLimit()
    {
        var member = new Member("1", "John Doe", "john@example.com", 5);

        Assert.Equal(5, member.MaxBooksAllowed);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WithInvalidName_ShouldThrowArgumentException(string invalidName)
    {
        Assert.Throws<ArgumentException>(() => 
            new Member("1", invalidName, "john@example.com"));
    }

    [Fact]
    public void CanBorrowMoreBooks_WhenUnderLimit_ShouldReturnTrue()
    {
        var member = new Member("1", "John Doe", "john@example.com", 3);

        Assert.True(member.CanBorrowMoreBooks());
    }

    [Fact]
    public void CanBorrowMoreBooks_WhenAtLimit_ShouldReturnFalse()
    {
        var member = new Member("1", "John Doe", "john@example.com", 2);
        member.BorrowBook("book1");
        member.BorrowBook("book2");

        Assert.False(member.CanBorrowMoreBooks());
    }

    [Fact]
    public void BorrowBook_WhenUnderLimit_ShouldAddBookToList()
    {
        var member = new Member("1", "John Doe", "john@example.com");

        member.BorrowBook("book1");

        Assert.Contains("book1", member.BorrowedBookIds);
        Assert.Single(member.BorrowedBookIds);
    }

    [Fact]
    public void BorrowBook_WhenAtLimit_ShouldThrowInvalidOperationException()
    {
        var member = new Member("1", "John Doe", "john@example.com", 1);
        member.BorrowBook("book1");

        Assert.Throws<InvalidOperationException>(() => member.BorrowBook("book2"));
    }

    [Fact]
    public void BorrowBook_WhenAlreadyBorrowed_ShouldThrowInvalidOperationException()
    {
        var member = new Member("1", "John Doe", "john@example.com");
        member.BorrowBook("book1");

        Assert.Throws<InvalidOperationException>(() => member.BorrowBook("book1"));
    }

    [Fact]
    public void ReturnBook_WhenBookBorrowed_ShouldRemoveFromList()
    {
        var member = new Member("1", "John Doe", "john@example.com");
        member.BorrowBook("book1");

        member.ReturnBook("book1");

        Assert.DoesNotContain("book1", member.BorrowedBookIds);
        Assert.Empty(member.BorrowedBookIds);
    }

    [Fact]
    public void ReturnBook_WhenBookNotBorrowed_ShouldThrowInvalidOperationException()
    {
        var member = new Member("1", "John Doe", "john@example.com");

        Assert.Throws<InvalidOperationException>(() => member.ReturnBook("book1"));
    }
}