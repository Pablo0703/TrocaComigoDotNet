namespace Domain.Entities
{
    public class Habilidade
    {
        public string Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string? Category { get; set; }
        public string? Description { get; set; }
        public string? Level { get; set; }

        public bool IsOffering { get; set; }
        public bool IsSeeking { get; set; }

        public double? HourlyRate { get; set; }
    }
}
