namespace CrmApp.Models.ViewModels;
public class CustomerDetailViewModel
{
    public Customer Customer { get; set; } = null!;
    public List<Project> Projects { get; set; } = new();
    public List<TaskItem> Tasks { get; set; } = new();
    public List<Invoice> Invoices { get; set; } = new();
}
