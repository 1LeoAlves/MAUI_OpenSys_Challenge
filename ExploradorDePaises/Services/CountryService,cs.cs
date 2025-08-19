using ExploradorDePaises.Models;
using System.Net.Http.Json;

namespace ExploradorDePaises.Services
{
    public class CountryService
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private const string BaseUrl = "https://restcountries.com/v3.1/all?fields=name,capital,currencies,flags,region";

        public async Task<List<Country>?> GetCountriesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Country>>(BaseUrl);
        }
    }
}
