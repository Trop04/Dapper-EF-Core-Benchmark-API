using BenchmarkDC.Models;

namespace BenchmarkDC.Repositories
{
    public interface IProductoEfRepository
    {
        Task<List<Producto>> GetAllAsync();

        Task<Producto?> GetByIdAsync(int id);

        Task<int> InsertAsync(ProductoBenchmark producto);
    }
}
