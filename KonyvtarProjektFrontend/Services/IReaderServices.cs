using KonyvtarProjekt.Classes;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KonyvtarProjektFrontend.Services
{
    public interface IReaderServices
    {
        Task<List<Readers>> GetAllAsync();

        Task AddReaderAsync(Readers reader);

        Task<Readers> GetReaderByIdAsync(int id);

        Task DeleteAsync(int id);

        Task UpdateAsync(int id, Readers reader);
    }
}
