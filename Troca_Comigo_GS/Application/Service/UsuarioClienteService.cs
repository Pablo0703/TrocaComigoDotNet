using Application.Interface;
using Presentation.DTOs;
using System.Net.Http.Json;
using Troca_Comigo_GS.Presentation.DTOs;

namespace Application.Service
{
    public class UsuarioClient : IUsuarioClient
    {
        private readonly HttpClient _http;

        public UsuarioClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<UsuarioDto> GetByIdAsync(string id)
        {
            var response = await _http.GetAsync($"/api/users/{id}");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<UsuarioDto>()
                   ?? throw new Exception("Erro ao desserializar usuário.");
        }

        public async Task<List<UsuarioDto>> GetAllAsync(int page, int size)
        {
            var response = await _http.GetAsync($"/api/users?page={page}&size={size}");

            response.EnsureSuccessStatusCode();

            var pageResult = await response.Content.ReadFromJsonAsync<PageDto<UsuarioDto>>();

            return pageResult?.Content ?? new List<UsuarioDto>();
        }
    }
}
