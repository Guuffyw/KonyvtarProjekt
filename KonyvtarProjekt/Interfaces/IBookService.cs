using KonyvtarProjekt.Classes;
using System;
using KonyvtarShared;

namespace KonyvtarProjekt.Interfaces
{
    public interface IBookService
    {
        Task<Books> GetBookByID(int id);
        Task<List<Books>> GetBook();
        Task AddBook(Books book);
        Task UpdateBook(Books book);
        Task DeleteBook(int id);
    }
}
