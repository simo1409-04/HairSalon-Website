using HairSalon.Data.Models;
using Microsoft.AspNetCore.Identity;
namespace HairSalon.Data.Models.Identity;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser<Guid>
{
    public override Guid Id { get; set; } 
    public virtual HairDresser? HairDresser { get; set; }
}
