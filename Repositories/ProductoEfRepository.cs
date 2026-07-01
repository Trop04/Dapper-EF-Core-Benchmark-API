using BenchmarkDC.Data;
using BenchmarkDC.Models;
using Microsoft.EntityFrameworkCore;

namespace BenchmarkDC.Repositories
{
    public class ProductoEfRepository : IProductoEfRepository
    {
        private readonly AppDbContext _context;

        public ProductoEfRepository(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Producto>> GetAllAsync()
        {
            return await _context.Productos
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Producto?> GetByIdAsync(
            int id)
        {
            return await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<int> InsertAsync(
            ProductoBenchmark producto)
        {
            _context.ProductosBenchmark.Add(producto);

            await _context.SaveChangesAsync();

            return producto.Id;
        }
    }
}
