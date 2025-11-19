using Application.Interface;
using Microsoft.AspNetCore.Mvc;
using Presentation.DTOs;
using Swashbuckle.AspNetCore.Annotations;
using Troca_Comigo_GS.Presentation.DTOs;

namespace Presentation.Controllers.v1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/match")]
    public class MatchController : ControllerBase
    {
        private readonly IMatchInterface _matchService;

        public MatchController(IMatchInterface matchService)
        {
            _matchService = matchService;
        }

        // Endpoint para gerar lista de matches com base no usuário informado
        [HttpGet("{usuarioId}")]
        [SwaggerOperation(
            Summary = "Gerar recomendações de usuários",
            Description = "Retorna uma lista de usuários com maior compatibilidade com o usuário informado."
        )]
        [SwaggerResponse(200, "Lista de matches gerada com sucesso", typeof(List<MatchDto>))]
        [SwaggerResponse(404, "Usuário não encontrado")]
        public async Task<IActionResult> GerarMatch(string usuarioId)
        {
            // Validação simples de entrada
            if (string.IsNullOrWhiteSpace(usuarioId))
                return BadRequest("O ID do usuário é obrigatório.");

            // Chama o MatchService para gerar resultado
            var matches = await _matchService.GerarMatchAsync(usuarioId);

            // Se não encontrar dados, pode retornar 404 opcionalmente
            if (matches == null || matches.Count == 0)
                return NotFound("Nenhum match encontrado para este usuário.");

            return Ok(matches);
        }
    }
}
