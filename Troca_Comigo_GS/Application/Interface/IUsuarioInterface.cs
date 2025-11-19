using Presentation.DTOs;

namespace Application.Interface
{
    public interface IUsuarioInterface
    {
        // Buscar um usuário pelo ID (dados vêm do Java)
        Task<UsuarioDto> BuscarPorIdAsync(string id);

        // Buscar lista de usuários (dados vêm do Java)
        Task<List<UsuarioDto>> BuscarTodosAsync(int page = 0, int size = 50);
    }
}
