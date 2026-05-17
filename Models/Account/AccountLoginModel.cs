using System.ComponentModel.DataAnnotations;

namespace dutdibi.Models;

public class AccountLoginModel
{

    [Required]
    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "example@gmail.com")]
    public string Email { get; set; } = null!;
    [Required]
    [Display(Name = "Şifre")]
    [DataType(DataType.Password, ErrorMessage = "Şifrenizi giriniz")]
    public string Password { get; set; } = null!;
    public bool BeniHatirla { get; set; }

}