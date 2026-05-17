namespace dutdibi.Models;


public class HomeViewModel
{
    // Birçok şehir tutabilmek için List kullanmalısın
    public List<Product> Products { get; set; } = new List<Product>();
    public List<Category> Categories { get; set; } = new List<Category>();
    public List<Slider> Sliders { get; set; } = new List<Slider>();
}
