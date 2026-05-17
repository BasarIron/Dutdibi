namespace dutdibi.Models
{
    public class CategoryEditModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public IFormFile? Image { get; set; }
        public bool IsActive { get; set; }
        public string? ExistingImage { get; set; } // Mevcut resmin adını burada saklayacağız
    }
}