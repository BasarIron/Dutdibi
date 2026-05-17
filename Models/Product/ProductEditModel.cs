namespace dutdibi.Models
{
    public class ProductEditModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public string Description { get; set; } = null!;
        public IFormFile? Image { get; set; }
        public bool IsActive { get; set; }
        public int CategoryId { get; set; }
        public string? ExistingImage { get; set; } // Mevcut resmin adını burada saklayacağız
    }
}