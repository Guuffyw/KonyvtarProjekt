using KonyvtarShared;
using System;

namespace KonyvtarProjektFrontend.Services
{
    public interface IBookServices
    {
        Task<List<Books>> GetAllAsync();

        Task AddPersonAsync(Books person);

        Task<Books> GetPersonByIdAsync(int id);

        Task DeleteAsync(int id);

        Task UpdateAsync(int id, Books book);
    }
}
