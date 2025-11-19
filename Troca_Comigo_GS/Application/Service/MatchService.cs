using Application.Interface;
using Application.Mappers;
using Domain.Entities;
using Presentation.DTOs;
using Troca_Comigo_GS.Application.Mappers;
using Troca_Comigo_GS.Presentation.DTOs;

namespace Application.Service
{
    public class MatchService : IMatchInterface
    {
        private readonly IUsuarioInterface _usuarioService;

        public MatchService(IUsuarioInterface usuarioService)
        {
            _usuarioService = usuarioService;
        }

        public async Task<List<MatchDto>> GerarMatchAsync(string usuarioId)
        {
            // 1️⃣ Buscar usuário base no Java
            var usuarioBaseDto = await _usuarioService.BuscarPorIdAsync(usuarioId);
            var usuarioBase = UsuarioMapper.FromDto(usuarioBaseDto);

            // 2️⃣ Buscar todos os usuários no Java
            var usuariosDto = await _usuarioService.BuscarTodosAsync(page: 0, size: 100);
            var usuarios = usuariosDto
                .Where(u => u.Id != usuarioBase.Id)
                .Select(UsuarioMapper.FromDto)
                .ToList();

            List<MatchDto> resultados = new();

            foreach (var candidato in usuarios)
            {
                var comuns = usuarioBase.Habilidades
                    .Where(a => candidato.Habilidades.Any(b => b.Name == a.Name))
                    .Select(h => h.Name)
                    .ToList();

                double score = CalcularScore(usuarioBase, candidato, comuns);

                resultados.Add(new MatchDto
                {
                    UsuarioId = candidato.Id,
                    FullName = candidato.FullName,
                    Score = score,
                    HabilidadesEmComum = comuns,
                    Links = new()
                });
            }

            return resultados.OrderByDescending(r => r.Score).ToList();
        }

        private double CalcularScore(Usuario baseUser, Usuario candidato, List<string> comuns)
        {
            double score = 0;

            score += comuns.Count * 25; // habilidades em comum

            if (candidato.AverageRating > 4)
                score += 10;

            if (candidato.TotalSessionsGiven > 10)
                score += 5;

            return Math.Min(score, 100);
        }
    }
}
