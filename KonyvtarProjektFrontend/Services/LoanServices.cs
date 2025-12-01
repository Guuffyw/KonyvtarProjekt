using KonyvtarProjekt.Classes;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace KonyvtarProjektFrontend.Services
{
    public class LoanServices : ILoanServices
    {
        private readonly HttpClient _httpClient;

        public LoanServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task AddLoanAsync(int bookId, int readerId)
        {
            var loanDto = new { BookId = bookId, ReaderId = readerId };
            var response = await _httpClient.PostAsJsonAsync("/loans", loanDto);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(int loanId)
        {
            await _httpClient.DeleteAsync($"loans/{loanId}");
        }


        public async Task<List<Loan>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Loan>>("/loans");
        }

        public async Task<Loan> GetLoanByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Loan>($"/loans/{id}");
        }

        public async Task<List<Loan>> GetLoansByReaderAsync(int readerId)
        {
            return await _httpClient.GetFromJsonAsync<List<Loan>>($"/loans/reader/{readerId}");
        }

        public async Task ReturnAsync(int loanId)
        {
            await _httpClient.PutAsync($"/loans/{loanId}", null);
        }

    }
}






