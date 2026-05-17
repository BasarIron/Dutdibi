namespace dutdibi.Models
{
    public class SliderEditModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public IFormFile Image { get; set; } = null!;
        public bool IsAvailable { get; set; } = true;
    }
}