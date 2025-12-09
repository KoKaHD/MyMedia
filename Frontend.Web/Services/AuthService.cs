using System.Net.Http.Json;
using System.Text.Json;

namespace Frontend.Web.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;
        private string? _token;

        public AuthService(HttpClient http)
        {
            _http = http;
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", new { email, password });
            if (!response.IsSuccessStatusCode) return false;

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            _token = result.GetProperty("token").GetString();
            _http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
            return true;
        }

        public void Logout()
        {
            _token = null;
            _http.DefaultRequestHeaders.Authorization = null;
        }

        public bool IsAuthenticated => !string.IsNullOrEmpty(_token);
    }
}
