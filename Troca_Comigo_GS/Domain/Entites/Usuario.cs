namespace Domain.Entities
{
    public class Usuario
    {
        public string Id { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public string? Bio { get; set; }
        public string? AvatarUrl { get; set; }

        public double TimeCredits { get; set; }
        public int TotalSessionsGiven { get; set; }
        public int TotalSessionsTaken { get; set; }
        public double AverageRating { get; set; }

        public string? Location { get; set; }
        public string? Timezone { get; set; }
        public string? LinkedinUrl { get; set; }

        public List<Habilidade> Habilidades { get; set; } = new();
    }
}
