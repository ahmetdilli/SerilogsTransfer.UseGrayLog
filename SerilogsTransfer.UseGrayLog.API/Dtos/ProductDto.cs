namespace SerilogsTransfer.UseGrayLog.API.Dtos
{
    public sealed class ProductDto
    {
        public string ProductName { get; set; } = default!;
        public decimal  Price  { get; set; }
        public int Stock { get; set; }
    }
}
