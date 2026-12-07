namespace SerilogsTransfer.UseGrayLog.API.Models
{
    public sealed class Product
    {
        public Product()
        {
            Id = Guid.CreateVersion7();
            CreateDate = DateTime.Now;
        }
        public Guid Id { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
