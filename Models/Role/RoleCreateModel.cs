using System.ComponentModel.DataAnnotations;

namespace dutdibi.Models;

public class RoleCreateModel
{
    [Required]
    [Display(Name = "Role Adi")]
    public string RoleAdi { get; set; } = null!;

}