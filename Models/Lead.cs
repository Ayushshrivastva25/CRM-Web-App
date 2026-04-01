using System.ComponentModel.DataAnnotations;
namespace CrmApp.Models;
public class Lead
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string Source { get; set; } = ""; // Website, Referral, Social, Cold Call, etc.
    public decimal Value { get; set; }
    public string Status { get; set; } = "New"; // New, Contacted, Interested, Won, Lost
    public string Notes { get; set; } = "";
    public int OrganisationId { get; set; }
    public Organisation? Organisation { get; set; }
    public int? ConvertedCustomerId { get; set; }
    public Customer? ConvertedCustomer { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
