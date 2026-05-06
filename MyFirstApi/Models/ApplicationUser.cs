using Microsoft.AspNetCore.Identity;
namespace MyFirstApi.Models;

public partial class ApplicationUser : IdentityUser 
{
    public string Address { get; set; } = null!;
    public int Age { get; set; }

}
