using Microsoft.AspNetCore.Identity;

namespace dutdibi.Models;

public class AppUser : IdentityUser<int>
{
    public string AdSoyad { get; set; } = null!;

}