namespace dutdibi.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public string Description { get; set; } = null!;
        public string Image { get; set; } = null!;
        public bool IsActive { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}