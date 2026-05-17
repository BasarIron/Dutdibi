namespace dutdibi.Models
{
    public class CategoryCreateModel
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public IFormFile Image { get; set; } = null!;
        public bool IsActive { get; set; }

    }
}