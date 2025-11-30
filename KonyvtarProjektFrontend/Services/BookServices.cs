using KonyvtarShared;
using System;
using System.Net.Http.Json;

namespace KonyvtarProjektFrontend.Services
{
    public class BookServices : IBookServices
    {
        private readonly HttpClient _httpClient;
        public BookServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task AddPersonAsync(Books book)
        {
            await _httpClient.PostAsJsonAsync("/books", book);
        }

        public async Task DeleteAsync(int id)
        {
            await _httpClient.DeleteAsync($"/books/{id}");
        }

        public async Task<List<Books>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Books>>("/books");
        }

        public async Task<Books> GetPersonByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Books>($"/books/{id}");
        }

        public async Task UpdateAsync(int id, Books book)
        {
            await _httpClient.PutAsJsonAsync($"/books/{id}", book);
        }
    }
}
