using KonyvtarProjekt.Classes;

namespace KonyvtarProjekt.Interfaces
{
    public interface ILoanService
    {
        Task<List<Loan>> GetAllLoans();
        Task<List<Loan>> GetLoansByReader(int readerId);
        Task BorrowBook(int bookId, int readerId);
        Task ReturnBook(int loanId);
    }
}
