using KonyvtarProjekt.Classes;

namespace KonyvtarProjekt.Interfaces
{
    public interface ILoanService
    {
        Task<List<Loan>> GetAllLoans();
        Task<List<Loan>> GetLoansByReader(int readerId);
        Task BorrowBook(int bookId, int readerId, DateTime daystoloan);
        Task ReturnBook(int loanId);
        Task DeleteLoanAsync(int loanId);

    }
}
