using BenchmarkDC.Data;
using BenchmarkDC.Repositories;
using BenchmarkDC.Repositories;
using BenchmarkDotNet.Attributes;
using Microsoft.EntityFrameworkCore;

namespace BenchmarkDC.Benchmarks
{
    [MemoryDiagnoser]
    [SimpleJob(
    launchCount: 3,
    warmupCount: 10,
    iterationCount: 30)]
    public class ProductoBenchmarker
    {
        private ServiceProvider _provider = null!;
        private IProductoEfRepository _efRepository = null!;
        private IProductoDapperRepository _dapperRepository = null!;

        [GlobalSetup]
        public void Setup()
        {
            var services = new ServiceCollection();

            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = "server=localhost;database=benchmarkapidb;user=root;password=";

            services.AddSingleton<IConfiguration>(config);
            services.AddDbContext<AppDbContext>(options =>
                options.UseMySql(connectionString,
        ServerVersion.AutoDetect(connectionString)));

            services.AddScoped<IProductoEfRepository, ProductoEfRepository>();
            services.AddScoped<IProductoDapperRepository, ProductoDapperRepository>();

            _provider = services.BuildServiceProvider();

            _efRepository = _provider.GetRequiredService<IProductoEfRepository>();
            _dapperRepository = _provider.GetRequiredService<IProductoDapperRepository>();
        }

        [Benchmark]
        public async Task EFCore_Select() => await _efRepository.GetAllAsync();

        [Benchmark]
        public async Task Dapper_Select() => await _dapperRepository.GetAllAsync();
    }
}
