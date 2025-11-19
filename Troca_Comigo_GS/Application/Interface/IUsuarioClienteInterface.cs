using Presentation.DTOs;

namespace Application.Interface
{
    public interface IUsuarioClient
    {
        Task<UsuarioDto> GetByIdAsync(string id);
        Task<List<UsuarioDto>> GetAllAsync(int page, int size);
    }
}
