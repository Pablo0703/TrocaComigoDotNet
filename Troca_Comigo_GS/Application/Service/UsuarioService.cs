using Application.Interface;
using Presentation.DTOs;

namespace Application.Service
{
    public class UsuarioService : IUsuarioInterface
    {
        private readonly IUsuarioClient _usuarioClient;

        public UsuarioService(IUsuarioClient usuarioClient)
        {
            _usuarioClient = usuarioClient;
        }

        public async Task<UsuarioDto> BuscarPorIdAsync(string id)
        {
            return await _usuarioClient.GetByIdAsync(id);
        }

        public async Task<List<UsuarioDto>> BuscarTodosAsync(int page = 0, int size = 50)
        {
            return await _usuarioClient.GetAllAsync(page, size);
        }
    }
}
