using Presentation.DTOs;

namespace Troca_Comigo_GS.Application.Mappers
{
    public static class HabilidadeMapper
    {
        // Converte DTO vindo do Java → Entity interna
        public static Habilidade FromDto(HabilidadeDto dto)
        {
            return new Habilidade
            {
                Id = dto.Id,
                Name = dto.Name,
                Category = dto.Category,
                Description = dto.Description,
                Level = dto.Level,
                IsOffering = dto.IsOffering,
                IsSeeking = dto.IsSeeking,
                HourlyRate = dto.HourlyRate
            };
        }

        // Converte Entity interna → DTO (caso precise enviar algo ao Java)
        public static HabilidadeDto ToDto(Habilidade entity)
        {
            return new HabilidadeDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Category = entity.Category,
                Description = entity.Description,
                Level = entity.Level,
                IsOffering = entity.IsOffering,
                IsSeeking = entity.IsSeeking,
                HourlyRate = entity.HourlyRate
            };
        }
    }
}