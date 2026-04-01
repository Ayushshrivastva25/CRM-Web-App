using System.ComponentModel.DataAnnotations;
namespace CrmApp.Models;
public class Organisation
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
    public string Currency { get; set; } = "INR";
    public string CurrencySymbol { get; set; } = "₹";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<AppUser> Users { get; set; } = new List<AppUser>();
    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public ICollection<Lead> Leads { get; set; } = new List<Lead>();
    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
