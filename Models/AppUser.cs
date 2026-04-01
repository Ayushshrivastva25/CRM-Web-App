using Microsoft.AspNetCore.Identity;
namespace CrmApp.Models;
public class AppUser : IdentityUser
{
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "Employee"; // "Admin" or "Employee"
    public int OrganisationId { get; set; }
    public Organisation? Organisation { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
