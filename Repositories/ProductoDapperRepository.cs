using BenchmarkDC.Models;
using BenchmarkDC.Repositories;
using Dapper;
using MySqlConnector;
using System.Data;

namespace BenchmarkDC.Repositories
{
    public class ProductoDapperRepository : IProductoDapperRepository
    {
        private readonly IConfiguration _configuration;

        public ProductoDapperRepository(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateConnection()
        {
            return new MySqlConnection(
                _configuration.GetConnectionString(
                    "DefaultConnection"));
        }

        public async Task<IEnumerable<Producto>> GetAllAsync()
        {
            const string sql =
            """
        SELECT *
        FROM Productos
        """;

            using var connection = CreateConnection();

            return await connection.QueryAsync<Producto>(
                sql);
        }

        public async Task<Producto?> GetByIdAsync(int id)
        {
            const string sql =
            """
        SELECT *
        FROM Productos
        WHERE Id = @Id
        """;

            using var connection = CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<Producto>(
                sql,
                new { Id = id });
        }

        public async Task<int> InsertAsync(
            Producto producto)
        {
            const string sql =
            """
        INSERT INTO ProductosBenchmark
        (
            Nombre,
            Precio,
            Stock,
            CategoriaId,
            FechaCreacion
        )
        VALUES
        (
            @Nombre,
            @Precio,
            @Stock,
            @CategoriaId,
            @FechaCreacion
        );

        SELECT LAST_INSERT_ID();
        """;

            using var connection = CreateConnection();

            return await connection.ExecuteScalarAsync<int>(
                sql,
                producto);
        }
    }
}
