using KonyvtarProjekt.Classes;

namespace KonyvtarProjektFrontend.Services
{
    public interface ILoanServices
    {
        Task<List<Loan>> GetAllAsync();
        Task AddLoanAsync(int bookId, int readerId);
        Task<Loan> GetLoanByIdAsync(int id);
        Task<List<Loan>> GetLoansByReaderAsync(int readerId);
        Task ReturnAsync(int loanId);
        Task DeleteAsync(int loanId);

    }
}
