using SerilogsTransfer.UseGrayLog.API.Models;

namespace SerilogsTransfer.UseGrayLog.API.Services
{
    public class ProductDataService
    {
        private readonly ILogger<ProductDataService> _logger;
        public ProductDataService(ILogger<ProductDataService> logger)
        {
            _logger = logger;
        }

        public static IList<Product> Products =
         [
            new Product { ProductName = "Product 1", Price = 1020, Stock = 22},
            new Product { ProductName = "Product 2", Price = 13320, Stock = 52},
            new Product { ProductName = "Product 3", Price = 3434, Stock = 533},
            new Product { ProductName = "Product 4", Price = 1242, Stock = 66}
         ];

        public Product GetProductById(IList<Product> products, Guid id)
        {
            _logger.LogInformation($"GetProductById methoda gelen id: {id}");

            try
            {
                var response = products.FirstOrDefault(x => x.Id == id);

                _logger.LogInformation($"Donen data: {response}");

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Hata oluştu {ex}");

                throw;
            }
        }
    }
}
