using System.ComponentModel.DataAnnotations;
namespace CrmApp.Models;
public class Transaction
{
    public int Id { get; set; }
    [Required] public string Description { get; set; } = "";
    public decimal Amount { get; set; }
    public string Type { get; set; } = "Earn"; // Earn, Spend
    public string Category { get; set; } = ""; // Invoice, Manual, Salary, etc.
    public int? InvoiceId { get; set; }
    public Invoice? Invoice { get; set; }
    public int OrganisationId { get; set; }
    public Organisation? Organisation { get; set; }
    public string AddedByUserId { get; set; } = "";
    public DateTime Date { get; set; } = DateTime.UtcNow;
}
