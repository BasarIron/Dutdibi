using System.ComponentModel.DataAnnotations;

namespace dutdibi.Models;

public class UserCreateModel
{
    [Required]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = null!;
    [Required]
    [Display(Name = "Email")]
    [EmailAddress()]
    public string Email { get; set; } = null!;
}