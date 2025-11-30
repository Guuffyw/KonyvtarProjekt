using KonyvtarProjekt.Classes;
using System.Net.Http.Json;

namespace KonyvtarProjektFrontend.Services
{
    public class ReaderServices : IReaderServices
    {
        private readonly HttpClient _httpClient;

        public ReaderServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task AddReaderAsync(Readers reader)
        {
            await _httpClient.PostAsJsonAsync("/readers", reader);
        }

        public async Task DeleteAsync(int id)
        {
            await _httpClient.DeleteAsync($"/readers/{id}");
        }

        public async Task<List<Readers>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Readers>>("/readers");
        }

        public async Task<Readers> GetReaderByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Readers>($"/readers/{id}");
        }

        public async Task UpdateAsync(int id, Readers reader)
        {
            await _httpClient.PutAsJsonAsync($"/readers/{id}", reader);
        }
    }
}
