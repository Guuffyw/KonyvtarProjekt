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
        public async Task BorrowBook(int bookId, int readerId, DateTime daystoloan)
        {
            var book = await _dbContext.Books.FindAsync(bookId);
            var reader = await _dbContext.Readers.FindAsync(readerId);

            if (book == null || reader == null)
            {
                _logger.LogWarning("Book or Reader not found.");
                return;
            }

            var loan = new Loan
            {
                BookId = bookId,
                ReaderId = readerId,
                BorrowedAt = DateTime.Now,
                ReturnedAt = daystoloan
            };

            await _dbContext.Loans.AddAsync(loan);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Loan created for BookId={bookId}, ReaderId={readerId}", bookId, readerId);
        }

        public async Task<List<Loan>> GetAllLoans()
        {
            return await _dbContext.Loans.ToListAsync();
        }

        public async Task<List<Loan>> GetLoansByReader(int readerId)
        {
            return await _dbContext.Loans
                .Where(l => l.ReaderId == readerId)
                .Include(l => l.Book)
                .ToListAsync();
        }

        public async Task ReturnBook(int loanId)
        {
            var loan = await _dbContext.Loans.FindAsync(loanId);

            if (loan == null)
            {
                _logger.LogWarning("Loan not found.");
                return;
            }

            loan.ReturnedAt = DateTime.Now;
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Book returned for LoanId {loanId}", loanId);
        }
        public async Task DeleteLoanAsync(int loanId)
        {
            var loan = await _dbContext.Loans.FindAsync(loanId);
            if (loan == null) return;

            _dbContext.Loans.Remove(loan);
            await _dbContext.SaveChangesAsync();
        }

    }
}
