using System.ComponentModel.DataAnnotations;
namespace CrmApp.Models;
public class Employee
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
    [Required] public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public string Department { get; set; } = "";
    public decimal Salary { get; set; }
    public string EmployeeCode { get; set; } = "";
    public string? LinkedUserId { get; set; }
    public AppUser? LinkedUser { get; set; }
    public int OrganisationId { get; set; }
    public Organisation? Organisation { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
