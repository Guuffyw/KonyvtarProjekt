using KonyvtarProjekt.Classes;
using KonyvtarProjekt.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KonyvtarProjekt.Services
{
    public class ReaderService : IReaderService
    {
        private readonly ILogger<ReaderService> _logger;
        private readonly ProjektContext _dbContext;

        public ReaderService(ILogger<ReaderService> logger, ProjektContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        public async Task AddReader(Readers reader)
        {
            if (reader is null)
            {
                return;
            }

            await _dbContext.Readers.AddAsync(reader);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Reader added: {@reader}", reader);
        }

        public async Task DeleteReader(int id)
        {
            var reader = await _dbContext.Readers.FindAsync(id);

            if (reader is null)
            {
                return;
            }

            _dbContext.Readers.Remove(reader);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Reader deleted");
        }

        public async Task<List<Readers>> GetReaders()
        {
            return await _dbContext.Readers.ToListAsync();
        }

        public async Task<Readers> GetReaderByID(int id)
        {
            var reader = await _dbContext.Readers.FindAsync(id);
            return reader;
        }

        public async Task UpdateReader(Readers reader)
        {
            var oldReader = await _dbContext.Readers.FindAsync(reader.id);

            if (oldReader is null)
            {
                _logger.LogWarning("Reader not found for id: {Id}", reader.id);
                return;
            }

            oldReader.Name = reader.Name;
            oldReader.Address = reader.Address;
            oldReader.Date = reader.Date;

            await _dbContext.SaveChangesAsync();
            _logger.LogInformation("Reader updated: {@reader}", oldReader);
        }
    }
}
