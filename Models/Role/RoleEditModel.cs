using System.ComponentModel.DataAnnotations;

namespace dutdibi.Models;

public class RoleEditModel
{
    public int Id { get; set; }
    [Required]
    [Display(Name = "Role Adi")]
    public string RoleAdi { get; set; } = null!;

}