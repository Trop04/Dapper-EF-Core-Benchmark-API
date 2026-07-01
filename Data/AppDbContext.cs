namespace BenchmarkDC.Data
{
    using BenchmarkDC.Models;
    using Microsoft.EntityFrameworkCore;

    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos => Set<Producto>();
        public DbSet<ProductoBenchmark> ProductosBenchmark => Set<ProductoBenchmark>();
        public DbSet<Categoria> Categorias => Set<Categoria>();
    }
}
