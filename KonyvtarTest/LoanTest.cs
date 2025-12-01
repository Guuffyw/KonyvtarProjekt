using KonyvtarProjekt;
using KonyvtarProjekt.Classes;
using KonyvtarProjekt.Services;
using KonyvtarShared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

public class LoanServiceTests
{
    private ProjektContext GetInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<ProjektContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new ProjektContext(options);
    }

    [Fact]
    public async Task BorrowBook_Should_CreateLoan()
    {
        using var context = GetInMemoryDb("Loan_Borrow");
        context.Books.Add(new Books { Name = "Book1", Author = "Author1", Publisher = "Pub1", Date = DateTime.Now });
        context.Readers.Add(new Readers { Name = "Reader1", Address = "Addr1", Date = DateTime.Now });
        await context.SaveChangesAsync();

        var service = new LoanService(new NullLogger<LoanService>(), context);
        var book = await context.Books.FirstAsync();
        var reader = await context.Readers.FirstAsync();

        await service.BorrowBook(book.id, reader.id);

        var loan = await context.Loans.FirstOrDefaultAsync();
        Assert.NotNull(loan);
        Assert.Equal(book.id, loan.BookId);
        Assert.Equal(reader.id, loan.ReaderId);
        Assert.Null(loan.ReturnedAt);
    }

    [Fact]
    public async Task ReturnBook_Should_SetReturnedAt()
    {
        using var context = GetInMemoryDb("Loan_Return");
        context.Books.Add(new Books { Name = "Book1", Author = "Author1", Publisher = "Pub1", Date = DateTime.Now });
        context.Readers.Add(new Readers { Name = "Reader1", Address = "Addr1", Date = DateTime.Now });
        await context.SaveChangesAsync();

        var book = await context.Books.FirstAsync();
        var reader = await context.Readers.FirstAsync();
        var loan = new Loan { BookId = book.id, ReaderId = reader.id, BorrowedAt = DateTime.Now };
        context.Loans.Add(loan);
        await context.SaveChangesAsync();

        var service = new LoanService(new NullLogger<LoanService>(), context);
        await service.ReturnBook(loan.Id);

        var dbLoan = await context.Loans.FirstAsync();
        Assert.NotNull(dbLoan.ReturnedAt);
    }
}
