using Mapster;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using SerilogsTransfer.UseGrayLog.API.Dtos;
using SerilogsTransfer.UseGrayLog.API.Models;
using SerilogsTransfer.UseGrayLog.API.Services;

namespace SerilogsTransfer.UseGrayLog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IList<Product> _products;
        private readonly ILogger<ProductsController> _logger;

        public ProductDataService _productDataService { get; }

        public ProductsController(ILogger<ProductsController> logger, ProductDataService productDataService)
        {
            _products = ProductDataService.Products;
            _logger = logger;
            _productDataService = productDataService;
        }

        [HttpGet("all")]
        public IActionResult GetAllProducts()
        {
            var allProducts = _products ?? ProductDataService.Products;

            return Ok(allProducts.OrderByDescending(x => x.CreateDate));
        }

        [HttpPost("add")]
        public IActionResult AddProduct([FromBody] ProductDto productDto)
        {
            if (productDto == null || _products == null)
            {
                throw new ArgumentNullException(nameof(productDto));
            }

            var productData = productDto.Adapt<Product>();

            _products.Add(productData);

            return Ok(_products.OrderByDescending(x => x.CreateDate));
        }

        [HttpGet("product/{id}")]
        public IActionResult GetProductById(Guid id)
        {
            if (id == null)
            {
                throw new ArgumentNullException("Id değeri null");
            }

            var product = _productDataService.GetProductById(_products, id);

            return Ok(product);
        }

        [HttpGet("test-log")]
        public IActionResult TestLog()
        {
            // 1. Microsoft ILogger
            _logger.LogInformation(
                "TEST 1 - Microsoft ILogger Controller Log");

            // 2. Serilog static logger
            Log.Information(
                "TEST 2 - Static Serilog Controller Log");

            // 3. Console
            Console.WriteLine(
                "TEST 3 - Console Controller Log");

            return Ok("Controller log test successful");
        }

        [HttpGet("error")]
        public IActionResult GenerateException()
        {
            _logger.LogInformation("GenerateException endpoint called");

            throw new Exception(
                "Test exception - Database connection failed!");
        }
    }
}
