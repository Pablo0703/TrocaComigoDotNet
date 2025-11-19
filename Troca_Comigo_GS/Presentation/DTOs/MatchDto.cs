using Presentation.Hateoas;

namespace Troca_Comigo_GS.Presentation.DTOs
{
    public class MatchDto
    {
        // ID do usuário encontrado como possível match
        public string UsuarioId { get; set; } = default!;

        // Nome do usuário recomendado
        public string FullName { get; set; } = default!;

        // Pontuação de similaridade (0 a 100)
        public double Score { get; set; }

        // Lista de habilidades em comum entre o usuário base e o match
        public List<string> HabilidadesEmComum { get; set; } = new();

        // Links HATEOAS para navegação (ex: detalhes do usuário no Java)
        public List<LinkDTO> Links { get; set; } = new();
    }

}
