using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;
using LibraryManagement.Domain.Services;
using Moq;

namespace LibraryManagement.Tests.Domain.Services;

public class BookBorrowingServiceTests
{
    private readonly Mock<IBookRepository> _mockBookRepository;
    private readonly Mock<IMemberRepository> _mockMemberRepository;
    private readonly Mock<INotificationService> _mockNotificationService;
    private readonly Mock<IDateTimeProvider> _mockDateTimeProvider;
    private readonly BookBorrowingService _service;
    private readonly DateTime _fixedDate = new DateTime(2024, 1, 15);

    public BookBorrowingServiceTests()
    {
        _mockBookRepository = new Mock<IBookRepository>();
        _mockMemberRepository = new Mock<IMemberRepository>();
        _mockNotificationService = new Mock<INotificationService>();
        _mockDateTimeProvider = new Mock<IDateTimeProvider>();
        
        _mockDateTimeProvider.Setup(x => x.UtcNow).Returns(_fixedDate);
        
        _service = new BookBorrowingService(
            _mockBookRepository.Object,
            _mockMemberRepository.Object,
            _mockNotificationService.Object,
            _mockDateTimeProvider.Object,
            14);
    }

    [Fact]
    public async Task BorrowBookAsync_WithValidBookAndMember_ShouldReturnTrue()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");
        var member = new Member("1", "John Doe", "john@example.com");

        _mockBookRepository.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(book);
        _mockMemberRepository.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(member);

        var result = await _service.BorrowBookAsync("1", "1");

        Assert.True(result);
        Assert.False(book.IsAvailable);
        Assert.Contains("1", member.BorrowedBookIds);
        _mockBookRepository.Verify(x => x.UpdateAsync(book), Times.Once);
        _mockMemberRepository.Verify(x => x.UpdateAsync(member), Times.Once);
        _mockNotificationService.Verify(x => x.SendBorrowConfirmationAsync(
            member.Email, book.Title, _fixedDate.AddDays(14)), Times.Once);
    }

    [Fact]
    public async Task BorrowBookAsync_WithNonExistentBook_ShouldThrowInvalidOperationException()
    {
        _mockBookRepository.Setup(x => x.GetByIdAsync("1")).ReturnsAsync((Book?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _service.BorrowBookAsync("1", "1"));
    }

    [Fact]
    public async Task BorrowBookAsync_WithUnavailableBook_ShouldReturnFalse()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");
        book.BorrowBook("other-member", _fixedDate, 14);
        var member = new Member("1", "John Doe", "john@example.com");

        _mockBookRepository.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(book);
        _mockMemberRepository.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(member);

        var result = await _service.BorrowBookAsync("1", "1");

        Assert.False(result);
        _mockBookRepository.Verify(x => x.UpdateAsync(It.IsAny<Book>()), Times.Never);
        _mockMemberRepository.Verify(x => x.UpdateAsync(It.IsAny<Member>()), Times.Never);
    }

    [Fact]
    public async Task BorrowBookAsync_WithMemberAtLimit_ShouldReturnFalse()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");
        var member = new Member("1", "John Doe", "john@example.com", 1);
        member.BorrowBook("other-book");

        _mockBookRepository.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(book);
        _mockMemberRepository.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(member);

        var result = await _service.BorrowBookAsync("1", "1");

        Assert.False(result);
        _mockBookRepository.Verify(x => x.UpdateAsync(It.IsAny<Book>()), Times.Never);
        _mockMemberRepository.Verify(x => x.UpdateAsync(It.IsAny<Member>()), Times.Never);
    }

    [Fact]
    public async Task ReturnBookAsync_WithValidBorrowedBook_ShouldReturnTrue()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");
        book.BorrowBook("1", _fixedDate, 14);
        var member = new Member("1", "John Doe", "john@example.com");
        member.BorrowBook("1");

        _mockBookRepository.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(book);
        _mockMemberRepository.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(member);

        var result = await _service.ReturnBookAsync("1", "1");

        Assert.True(result);
        Assert.True(book.IsAvailable);
        Assert.DoesNotContain("1", member.BorrowedBookIds);
        _mockBookRepository.Verify(x => x.UpdateAsync(book), Times.Once);
        _mockMemberRepository.Verify(x => x.UpdateAsync(member), Times.Once);
        _mockNotificationService.Verify(x => x.SendReturnConfirmationAsync(
            member.Email, book.Title), Times.Once);
    }

    [Fact]
    public async Task ReturnBookAsync_WithWrongBorrower_ShouldReturnFalse()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");
        book.BorrowBook("other-member", _fixedDate, 14);
        var member = new Member("1", "John Doe", "john@example.com");

        _mockBookRepository.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(book);
        _mockMemberRepository.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(member);

        var result = await _service.ReturnBookAsync("1", "1");

        Assert.False(result);
        _mockBookRepository.Verify(x => x.UpdateAsync(It.IsAny<Book>()), Times.Never);
        _mockMemberRepository.Verify(x => x.UpdateAsync(It.IsAny<Member>()), Times.Never);
    }
}