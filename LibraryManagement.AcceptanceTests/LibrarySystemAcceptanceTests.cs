using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;
using LibraryManagement.Domain.Services;
using LibraryManagement.Infrastructure.Repositories;
using LibraryManagement.Infrastructure.Services;

namespace LibraryManagement.AcceptanceTests;

public class LibrarySystemAcceptanceTests
{
    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly INotificationService _notificationService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly BookBorrowingService _borrowingService;
    private readonly OverdueBookService _overdueService;

    public LibrarySystemAcceptanceTests()
    {
        _bookRepository = new InMemoryBookRepository();
        _memberRepository = new InMemoryMemberRepository();
        _notificationService = new EmailNotificationService();
        _dateTimeProvider = new SystemDateTimeProvider();
        
        _borrowingService = new BookBorrowingService(
            _bookRepository, 
            _memberRepository, 
            _notificationService, 
            _dateTimeProvider);
            
        _overdueService = new OverdueBookService(
            _bookRepository,
            _memberRepository,
            _notificationService,
            _dateTimeProvider);
    }

    [Fact]
    public async Task GivenLibrarySystem_WhenMemberBorrowsBook_ThenBookBecomesUnavailable()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");
        var member = new Member("1", "John Doe", "john@example.com");
        
        await _bookRepository.AddAsync(book);
        await _memberRepository.AddAsync(member);

        var result = await _borrowingService.BorrowBookAsync("1", "1");

        Assert.True(result);
        
        var updatedBook = await _bookRepository.GetByIdAsync("1");
        var updatedMember = await _memberRepository.GetByIdAsync("1");
        
        Assert.NotNull(updatedBook);
        Assert.NotNull(updatedMember);
        Assert.False(updatedBook.IsAvailable);
        Assert.Contains("1", updatedMember.BorrowedBookIds);
    }

    [Fact]
    public async Task GivenBorrowedBook_WhenMemberReturnsBook_ThenBookBecomesAvailable()
    {
        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");
        var member = new Member("1", "John Doe", "john@example.com");
        
        await _bookRepository.AddAsync(book);
        await _memberRepository.AddAsync(member);
        await _borrowingService.BorrowBookAsync("1", "1");

        var result = await _borrowingService.ReturnBookAsync("1", "1");

        Assert.True(result);
        
        var updatedBook = await _bookRepository.GetByIdAsync("1");
        var updatedMember = await _memberRepository.GetByIdAsync("1");
        
        Assert.NotNull(updatedBook);
        Assert.NotNull(updatedMember);
        Assert.True(updatedBook.IsAvailable);
        Assert.DoesNotContain("1", updatedMember.BorrowedBookIds);
    }

    [Fact]
    public async Task GivenMemberAtBorrowingLimit_WhenTryingToBorrowAnotherBook_ThenBorrowingShouldFail()
    {
        var book1 = new Book("1", "Clean Code", "Robert Martin", "123-456");
        var book2 = new Book("2", "TDD by Example", "Kent Beck", "789-012");
        var member = new Member("1", "John Doe", "john@example.com", 1);
        
        await _bookRepository.AddAsync(book1);
        await _bookRepository.AddAsync(book2);
        await _memberRepository.AddAsync(member);
        
        await _borrowingService.BorrowBookAsync("1", "1");

        var result = await _borrowingService.BorrowBookAsync("2", "1");

        Assert.False(result);
        
        var book2AfterAttempt = await _bookRepository.GetByIdAsync("2");
        Assert.NotNull(book2AfterAttempt);
        Assert.True(book2AfterAttempt.IsAvailable);
    }

    [Fact]
    public async Task GivenMultipleBooks_WhenSearchingForAvailableBooks_ThenOnlyAvailableBooksAreReturned()
    {
        var book1 = new Book("1", "Clean Code", "Robert Martin", "123-456");
        var book2 = new Book("2", "TDD by Example", "Kent Beck", "789-012");
        var book3 = new Book("3", "Refactoring", "Martin Fowler", "345-678");
        var member = new Member("1", "John Doe", "john@example.com");
        
        await _bookRepository.AddAsync(book1);
        await _bookRepository.AddAsync(book2);
        await _bookRepository.AddAsync(book3);
        await _memberRepository.AddAsync(member);
        
        await _borrowingService.BorrowBookAsync("2", "1");

        var availableBooks = await _bookRepository.GetAvailableBooksAsync();

        Assert.Equal(2, availableBooks.Count());
        Assert.Contains(availableBooks, b => b.Id == "1");
        Assert.Contains(availableBooks, b => b.Id == "3");
        Assert.DoesNotContain(availableBooks, b => b.Id == "2");
    }

    [Fact]
    public async Task GivenOverdueBooks_WhenCheckingForOverdueBooks_ThenOverdueBooksAreIdentified()
    {
        var pastDate = DateTime.UtcNow.AddDays(-20);
        var mockDateTimeProvider = new MockDateTimeProvider(pastDate);
        var pastBorrowingService = new BookBorrowingService(
            _bookRepository, 
            _memberRepository, 
            _notificationService, 
            mockDateTimeProvider);

        var book = new Book("1", "Clean Code", "Robert Martin", "123-456");
        var member = new Member("1", "John Doe", "john@example.com");
        
        await _bookRepository.AddAsync(book);
        await _memberRepository.AddAsync(member);
        
        await pastBorrowingService.BorrowBookAsync("1", "1");

        var overdueBooks = await _overdueService.GetOverdueBooksAsync();

        Assert.Single(overdueBooks);
        Assert.Equal("1", overdueBooks.First().Id);
    }

    private class MockDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow { get; }

        public MockDateTimeProvider(DateTime fixedDateTime)
        {
            UtcNow = fixedDateTime;
        }
    }
}