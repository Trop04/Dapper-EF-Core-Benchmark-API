namespace BenchmarkDC.Models
{
    public class ProductoBenchmark
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public int CategoriaId { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}
