using Domain.Entities;
using Frontend.Web.Pages;
using System.Net.Http.Json;

namespace Frontend.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;

        public ApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Produto>?> GetProdutosAsync() =>
            await _http.GetFromJsonAsync<List<Produto>>("api/produtos");

        public async Task<List<Categoria>?> GetCategoriasAsync() =>
            await _http.GetFromJsonAsync<List<Categoria>>("api/categorias");

        public async Task<List<Produto>?> GetProdutosByCategoriaAsync(int categoriaId) =>
            await _http.GetFromJsonAsync<List<Produto>>($"api/categorias/{categoriaId}/produtos");
    }
}
