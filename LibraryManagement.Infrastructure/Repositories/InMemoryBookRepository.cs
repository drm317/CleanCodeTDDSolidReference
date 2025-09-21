using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;

namespace LibraryManagement.Infrastructure.Repositories;

public class InMemoryBookRepository : IBookRepository
{
    private readonly Dictionary<string, Book> _books = new();

    public Task<Book?> GetByIdAsync(string id)
    {
        _books.TryGetValue(id, out var book);
        return Task.FromResult(book);
    }

    public Task<IEnumerable<Book>> GetAllAsync()
    {
        return Task.FromResult(_books.Values.AsEnumerable());
    }

    public Task<IEnumerable<Book>> GetAvailableBooksAsync()
    {
        var availableBooks = _books.Values.Where(b => b.IsAvailable);
        return Task.FromResult(availableBooks);
    }

    public Task<IEnumerable<Book>> GetOverdueBooksAsync(DateTime currentDate)
    {
        var overdueBooks = _books.Values.Where(b => b.IsOverdue(currentDate));
        return Task.FromResult(overdueBooks);
    }

    public Task AddAsync(Book book)
    {
        if (_books.ContainsKey(book.Id))
            throw new InvalidOperationException($"Book with ID {book.Id} already exists");

        _books[book.Id] = book;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Book book)
    {
        if (!_books.ContainsKey(book.Id))
            throw new InvalidOperationException($"Book with ID {book.Id} not found");

        _books[book.Id] = book;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string id)
    {
        _books.Remove(id);
        return Task.CompletedTask;
    }
}