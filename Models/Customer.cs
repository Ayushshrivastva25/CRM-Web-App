using System.ComponentModel.DataAnnotations;
namespace CrmApp.Models;
public class Customer
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string Company { get; set; } = "";
    public string Address { get; set; } = "";
    public string Notes { get; set; } = "";
    public int OrganisationId { get; set; }
    public Organisation? Organisation { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
