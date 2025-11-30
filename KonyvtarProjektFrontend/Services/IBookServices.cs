using KonyvtarShared;
using System;

namespace KonyvtarProjektFrontend.Services
{
    public interface IBookServices
    {
        Task<List<Books>> GetAllAsync();

        Task AddBookAsync(Books book);

        Task<Books> GetBookByIdAsync(int id);

        Task DeleteAsync(int id);

        Task UpdateAsync(int id, Books book);
    }
}
