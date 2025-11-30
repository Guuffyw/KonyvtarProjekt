using KonyvtarProjekt.Classes;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KonyvtarProjekt.Interfaces
{
    public interface IReaderService
    {
        Task<Readers> GetReaderByID(int id);
        Task<List<Readers>> GetReaders();
        Task AddReader(Readers reader);
        Task UpdateReader(Readers reader);
        Task DeleteReader(int id);
    }
}
