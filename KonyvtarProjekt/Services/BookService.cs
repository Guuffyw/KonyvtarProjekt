using KonyvtarProjekt.Classes;
using KonyvtarProjekt.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using KonyvtarShared;

namespace KonyvtarProjekt.Services
{
    public class BookService : IBookService
    {
        private readonly ILogger<BookService> _logger;
        private readonly ProjektContext _dbContext;
        public BookService(ILogger<BookService> logger, ProjektContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }
        public async Task AddBook(Books book)
        {
            if (book is null)
            {
                return;
            }

            await _dbContext.Books.AddAsync(book);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Book added: {@book}", book);
        }

        public async Task DeleteBook(int id)
        {
            var book = await _dbContext.Books.FindAsync(id);

            if (book is null)
            {
                return;
            }

            _dbContext.Books.Remove(book);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Book deleted");
        }

        public async Task<List<Books>> GetBook()
        {
            return await _dbContext.Books.ToListAsync();
        }

        public async Task<Books> GetBookByID(int id)
        {
            var book = await _dbContext.Books.FindAsync(id);

            return book;
        }

        public async Task UpdateBook(Books book)
        {
            var oldbook = await _dbContext.Books.FindAsync(book.id);

            if (oldbook is null)
            {
                _logger.LogWarning("Book not found for id: {Id}", book.id);
                return;
            }

            oldbook.Name = book.Name;
            oldbook.Author = book.Author;
            oldbook.Date = book.Date;
            oldbook.Publisher = book.Publisher;

            await _dbContext.SaveChangesAsync();
            _logger.LogInformation("Book updated: {@book}", oldbook);
        }
    }
}
