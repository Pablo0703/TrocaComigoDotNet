namespace Troca_Comigo_GS.Presentation.DTOs
{
    public class PageDto<T>
    {
        public List<T> Content { get; set; } = new();

        public int Number { get; set; }
        public int Size { get; set; }
        public int TotalPages { get; set; }
        public long TotalElements { get; set; }

        public bool First { get; set; }
        public bool Last { get; set; }
        public int NumberOfElements { get; set; }
        public bool Empty { get; set; }
    }
}
