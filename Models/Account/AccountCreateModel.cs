using System.ComponentModel.DataAnnotations;

namespace dutdibi.Models;

public class AccountCreateModel
{
    [Required]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = null!;
    [Required]
    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "example@gmail.com")]
    public string Email { get; set; } = null!;
    [Required]
    [Display(Name = "Şifre")]
    [DataType(DataType.Password, ErrorMessage = "Şifrenizi giriniz")]
    public string Password { get; set; } = null!;
    [Required]
    [Display(Name = "Şifre")]
    [DataType(DataType.Password, ErrorMessage = "Şifrenizi tekrar giriniz")]
    [Compare("Password", ErrorMessage = "Şifre eşleşmiyor!")]
    public string ConfirmPassword { get; set; } = null!;
}