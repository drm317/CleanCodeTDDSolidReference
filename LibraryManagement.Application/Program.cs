using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;
using LibraryManagement.Domain.Services;
using LibraryManagement.Infrastructure.Repositories;
using LibraryManagement.Infrastructure.Services;

var bookRepository = new InMemoryBookRepository();
var memberRepository = new InMemoryMemberRepository();
var notificationService = new EmailNotificationService();
var dateTimeProvider = new SystemDateTimeProvider();

var borrowingService = new BookBorrowingService(
    bookRepository,
    memberRepository,
    notificationService,
    dateTimeProvider);

var overdueService = new OverdueBookService(
    bookRepository,
    memberRepository,
    notificationService,
    dateTimeProvider);

Console.WriteLine("=== Library Management System Demo ===");
Console.WriteLine("Demonstrating SOLID principles, TDD, and Clean Code\n");

Console.WriteLine("1. Adding books and members to the system...");
var book1 = new Book("1", "Clean Code", "Robert C. Martin", "978-0132350884");
var book2 = new Book("2", "Test Driven Development", "Kent Beck", "978-0321146533");
var book3 = new Book("3", "Refactoring", "Martin Fowler", "978-0134757599");

await bookRepository.AddAsync(book1);
await bookRepository.AddAsync(book2);
await bookRepository.AddAsync(book3);

var member1 = new Member("1", "Alice Johnson", "alice@example.com");
var member2 = new Member("2", "Bob Smith", "bob@example.com", 2);

await memberRepository.AddAsync(member1);
await memberRepository.AddAsync(member2);

Console.WriteLine("✓ Books and members added successfully\n");

Console.WriteLine("2. Demonstrating book borrowing...");
var borrowResult1 = await borrowingService.BorrowBookAsync("1", "1");
Console.WriteLine($"Alice borrowed Clean Code: {borrowResult1}");

var borrowResult2 = await borrowingService.BorrowBookAsync("2", "1");
Console.WriteLine($"Alice borrowed TDD by Example: {borrowResult2}");

var borrowResult3 = await borrowingService.BorrowBookAsync("3", "1");
Console.WriteLine($"Alice tried to borrow Refactoring: {borrowResult3}");

Console.WriteLine();

Console.WriteLine("3. Checking available books...");
var availableBooks = await bookRepository.GetAvailableBooksAsync();
Console.WriteLine($"Available books: {availableBooks.Count()}");
foreach (var book in availableBooks)
{
    Console.WriteLine($"  - {book.Title} by {book.Author}");
}

Console.WriteLine();

Console.WriteLine("4. Demonstrating book return...");
var returnResult = await borrowingService.ReturnBookAsync("1", "1");
Console.WriteLine($"Alice returned Clean Code: {returnResult}");

Console.WriteLine();

Console.WriteLine("5. Final available books count...");
var finalAvailableBooks = await bookRepository.GetAvailableBooksAsync();
Console.WriteLine($"Available books: {finalAvailableBooks.Count()}");

Console.WriteLine();
Console.WriteLine("=== Demo completed successfully! ===");
Console.WriteLine("\nThis demo showcased:");
Console.WriteLine("✓ Single Responsibility Principle (SRP) - Each class has one reason to change");
Console.WriteLine("✓ Open/Closed Principle (OCP) - Extensions through interfaces");
Console.WriteLine("✓ Liskov Substitution Principle (LSP) - Interfaces can be substituted");
Console.WriteLine("✓ Interface Segregation Principle (ISP) - Small, focused interfaces");
Console.WriteLine("✓ Dependency Inversion Principle (DIP) - Dependencies on abstractions");
Console.WriteLine("✓ Test-Driven Development (TDD) - Tests written first");
Console.WriteLine("✓ Clean Code practices - Readable, maintainable code");
