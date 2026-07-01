using BenchmarkDC.Models;

namespace BenchmarkDC.Repositories
{

    public interface IProductoDapperRepository
    {
        Task<IEnumerable<Producto>> GetAllAsync();
        Task<Producto?> GetByIdAsync(int id);
        Task<int> InsertAsync(Producto producto);
    }
}
