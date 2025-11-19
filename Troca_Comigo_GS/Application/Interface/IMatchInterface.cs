using Presentation.DTOs;
using Troca_Comigo_GS.Presentation.DTOs;

namespace Application.Interface
{
    public interface IMatchInterface
    {
        Task<List<MatchDto>> GerarMatchAsync(string usuarioId);
    }
}
