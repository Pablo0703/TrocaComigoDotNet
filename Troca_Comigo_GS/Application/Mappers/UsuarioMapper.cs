namespace Troca_Comigo_GS.Application.Mappers
{
    public static class UsuarioMapper
    {
        // DTO vindo do Java -> Entity interna
        public static Usuario FromDto(UsuarioDto dto)
        {
            return new Usuario
            {
                Id = dto.Id,
                FullName = dto.FullName,
                Bio = dto.Bio,
                AvatarUrl = dto.AvatarUrl,
                TimeCredits = dto.TimeCredits,
                TotalSessionsGiven = dto.TotalSessionsGiven,
                TotalSessionsTaken = dto.TotalSessionsTaken,
                AverageRating = dto.AverageRating,
                Location = dto.Location,
                Timezone = dto.Timezone,
                LinkedinUrl = dto.LinkedinUrl,

                // Mapeamento da lista de habilidades
                Habilidades = dto.Habilidades
                    .Select(h => HabilidadeMapper.FromDto(h))
                    .ToList()
            };
        }

        // Entity interna -> DTO (caso precise)
        public static UsuarioDto ToDto(Usuario entity)
        {
            return new UsuarioDto
            {
                Id = entity.Id,
                FullName = entity.FullName,
                Bio = entity.Bio,
                AvatarUrl = entity.AvatarUrl,
                TimeCredits = entity.TimeCredits,
                TotalSessionsGiven = entity.TotalSessionsGiven,
                TotalSessionsTaken = entity.TotalSessionsTaken,
                AverageRating = entity.AverageRating,
                Location = entity.Location,
                Timezone = entity.Timezone,
                LinkedinUrl = entity.LinkedinUrl,

                Habilidades = entity.Habilidades
                    .Select(h => HabilidadeMapper.ToDto(h))
                    .ToList()
            };
        }
    }
}