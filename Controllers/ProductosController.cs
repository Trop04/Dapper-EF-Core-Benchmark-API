using BenchmarkDC.Models;
using BenchmarkDC.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BenchmarkDC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoEfRepository _efRepository;
        private readonly IProductoDapperRepository _dapperRepository;

        public ProductosController(
            IProductoEfRepository efRepository,
            IProductoDapperRepository dapperRepository)
        {
            _efRepository = efRepository;
            _dapperRepository = dapperRepository;
        }

        [HttpGet("ef/{id}")]
        public async Task<IActionResult> GetByIdEf(int id)
        {
            var producto = await _efRepository.GetByIdAsync(id);
            return producto is null ? NotFound() : Ok(producto);
        }

        [HttpGet("dapper/{id}")]
        public async Task<IActionResult> GetByIdDapper(int id)
        {
            var producto = await _dapperRepository.GetByIdAsync(id);
            return producto is null ? NotFound() : Ok(producto);
        }

        [HttpGet("ef")]
        public async Task<IActionResult> GetAllEf()
        {
            var productos = await _efRepository.GetAllAsync();
            return Ok(productos);
        }

        [HttpGet("dapper")]
        public async Task<IActionResult> GetAllDapper()
        {
            var productos = await _dapperRepository.GetAllAsync();
            return Ok(productos);
        }

        [HttpPost("ef")]
        public async Task<IActionResult> AddEf(ProductoBenchmark producto)
        {
            var id = await _efRepository.InsertAsync(producto);
            return Ok(new { Id = id });
        }

        [HttpPost("dapper")]
        public async Task<IActionResult> AddDapper(Producto producto)
        {
            var id = await _dapperRepository.InsertAsync(producto);
            return Ok(new { Id = id });
        }
    }
}
