using System.ComponentModel.DataAnnotations;
namespace CrmApp.Models;
public class Project
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime? DueDate { get; set; }
    public string Status { get; set; } = "Ongoing"; // Ongoing, Done, Due
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public int OrganisationId { get; set; }
    public Organisation? Organisation { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
