namespace SmartShop.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }

        // ADD THESE (to stop errors)
        public string Description { get; set; }
    }
}
