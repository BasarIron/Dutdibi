namespace dutdibi.Models
{
    public class ProductCreateModel
    {
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public string Description { get; set; } = null!;
        public IFormFile Image { get; set; } = null!;
        public bool IsActive { get; set; }
        public int CategoryId { get; set; }
    }
}