using System.ComponentModel.DataAnnotations;
namespace CrmApp.Models;
public class Invoice
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public List<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
    public decimal SubTotal { get; set; }
    public decimal TaxPercent { get; set; } = 18;
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = "Due"; // Due, Paid
    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; }
    public string Notes { get; set; } = "";
    public int OrganisationId { get; set; }
    public Organisation? Organisation { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
