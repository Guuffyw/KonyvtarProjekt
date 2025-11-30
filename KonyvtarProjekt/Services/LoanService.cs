using KonyvtarProjekt.Classes;
using KonyvtarProjekt.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KonyvtarProjekt.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILogger<LoanService> _logger;
        private readonly ProjektContext _dbContext;
        public LoanService(ILogger<LoanService> logger, ProjektContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }
        public Task BorrowBook(int bookId, int readerId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Loan>> GetAllLoans()
        {
            return await _dbContext.Loans.ToListAsync();
        }

        public Task<List<Loan>> GetLoansByReader(int readerId)
        {
            throw new NotImplementedException();
        }

        public Task ReturnBook(int loanId)
        {
            throw new NotImplementedException();
        }
    }
}
