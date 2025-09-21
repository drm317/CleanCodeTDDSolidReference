using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;

namespace LibraryManagement.Domain.Services;

public class BookBorrowingService
{
    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly INotificationService _notificationService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly int _loanPeriodDays;

    public BookBorrowingService(
        IBookRepository bookRepository,
        IMemberRepository memberRepository,
        INotificationService notificationService,
        IDateTimeProvider dateTimeProvider,
        int loanPeriodDays = 14)
    {
        _bookRepository = bookRepository ?? throw new ArgumentNullException(nameof(bookRepository));
        _memberRepository = memberRepository ?? throw new ArgumentNullException(nameof(memberRepository));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        _loanPeriodDays = loanPeriodDays;
    }

    public async Task<bool> BorrowBookAsync(string bookId, string memberId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book == null)
            throw new InvalidOperationException($"Book with ID {bookId} not found");

        var member = await _memberRepository.GetByIdAsync(memberId);
        if (member == null)
            throw new InvalidOperationException($"Member with ID {memberId} not found");

        if (!book.IsAvailable)
            return false;

        if (!member.CanBorrowMoreBooks())
            return false;

        var borrowDate = _dateTimeProvider.UtcNow;
        book.BorrowBook(memberId, borrowDate, _loanPeriodDays);
        member.BorrowBook(bookId);

        await _bookRepository.UpdateAsync(book);
        await _memberRepository.UpdateAsync(member);

        await _notificationService.SendBorrowConfirmationAsync(
            member.Email, 
            book.Title, 
            borrowDate.AddDays(_loanPeriodDays));

        return true;
    }

    public async Task<bool> ReturnBookAsync(string bookId, string memberId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book == null)
            throw new InvalidOperationException($"Book with ID {bookId} not found");

        var member = await _memberRepository.GetByIdAsync(memberId);
        if (member == null)
            throw new InvalidOperationException($"Member with ID {memberId} not found");

        if (book.BorrowerId != memberId)
            return false;

        book.ReturnBook();
        member.ReturnBook(bookId);

        await _bookRepository.UpdateAsync(book);
        await _memberRepository.UpdateAsync(member);

        await _notificationService.SendReturnConfirmationAsync(member.Email, book.Title);

        return true;
    }
}