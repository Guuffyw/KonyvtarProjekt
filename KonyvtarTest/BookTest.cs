using KonyvtarProjekt;
using KonyvtarProjekt.Services;
using KonyvtarShared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

public class BookServiceTests
{
    private ProjektContext GetInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<ProjektContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new ProjektContext(options);
    }

    [Fact]
    public async Task AddBook_Should_AddBook()
    {
        using var context = GetInMemoryDb("Book_Add");
        var service = new BookService(new NullLogger<BookService>(), context);

        var book = new Books
        {
            Name = "Test Book",
            Author = "Author Name",
            Publisher = "Publisher Name",
            Date = DateTime.Now
        };

        await service.AddBook(book);

        var dbBook = await context.Books.FirstOrDefaultAsync();
        Assert.NotNull(dbBook);
        Assert.Equal("Test Book", dbBook.Name);
    }

    [Fact]
    public async Task DeleteBook_Should_RemoveBook()
    {
        using var context = GetInMemoryDb("Book_Delete");
        context.Books.Add(new Books { Name = "ToDelete", Author = "Author", Publisher = "Pub", Date = DateTime.Now });
        await context.SaveChangesAsync();

        var service = new BookService(new NullLogger<BookService>(), context);
        var book = await context.Books.FirstAsync();
        await service.DeleteBook(book.id);

        Assert.Empty(await context.Books.ToListAsync());
    }

    [Fact]
    public void Validation_Should_Fail_On_Whitespace()
    {
        var book = new Books { Name = "   ", Author = "   ", Publisher = "   ", Date = DateTime.Now };
        var results = new List<ValidationResult>();
        var context = new ValidationContext(book);

        var isValid = Validator.TryValidateObject(book, context, results, true);

        Assert.False(isValid);
        Assert.Equal(3, results.Count); // Name, Author, Publisher
    }
}
