using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;

namespace LibraryManagement.Domain.Services;

public class OverdueBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly INotificationService _notificationService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public OverdueBookService(
        IBookRepository bookRepository,
        IMemberRepository memberRepository,
        INotificationService notificationService,
        IDateTimeProvider dateTimeProvider)
    {
        _bookRepository = bookRepository ?? throw new ArgumentNullException(nameof(bookRepository));
        _memberRepository = memberRepository ?? throw new ArgumentNullException(nameof(memberRepository));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<IEnumerable<Book>> GetOverdueBooksAsync()
    {
        var currentDate = _dateTimeProvider.UtcNow;
        return await _bookRepository.GetOverdueBooksAsync(currentDate);
    }

    public async Task SendOverdueNotificationsAsync()
    {
        var overdueBooks = await GetOverdueBooksAsync();

        foreach (var book in overdueBooks)
        {
            if (book.BorrowerId != null)
            {
                var member = await _memberRepository.GetByIdAsync(book.BorrowerId);
                if (member != null && book.DueDate.HasValue)
                {
                    await _notificationService.SendOverdueNotificationAsync(
                        member.Email,
                        book.Title,
                        book.DueDate.Value);
                }
            }
        }
    }
}