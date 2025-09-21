using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Domain.Interfaces;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(string id);
    Task<IEnumerable<Book>> GetAllAsync();
    Task<IEnumerable<Book>> GetAvailableBooksAsync();
    Task<IEnumerable<Book>> GetOverdueBooksAsync(DateTime currentDate);
    Task AddAsync(Book book);
    Task UpdateAsync(Book book);
    Task DeleteAsync(string id);
}