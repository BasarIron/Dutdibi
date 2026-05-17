using System.ComponentModel.DataAnnotations;

namespace dutdibi.Models;

public class UserEditModel
{
    public int Id { get; set; }
    [Required]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = null!;
    [Required]
    [Display(Name = "Email")]
    [EmailAddress()]
    public string Email { get; set; } = null!;

    [Display(Name = "Şifre")]
    [DataType(DataType.Password, ErrorMessage = "Şifrenizi giriniz")]
    public string? Password { get; set; }

    [Display(Name = "Şifre")]
    [DataType(DataType.Password, ErrorMessage = "Şifrenizi tekrar giriniz")]
    [Compare("Password", ErrorMessage = "Şifre eşleşmiyor!")]
    public string? ConfirmPassword { get; set; }

    public IList<string>? SelectedRoles { get; set; }
}