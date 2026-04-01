using System.ComponentModel.DataAnnotations;
namespace CrmApp.Models;
public class TaskItem
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime? DueDate { get; set; }
    public string Status { get; set; } = "Ongoing"; // Ongoing, Done, Due
    public int? ProjectId { get; set; }
    public Project? Project { get; set; }
    public string? AssignedToUserId { get; set; }
    public AppUser? AssignedTo { get; set; }
    public int OrganisationId { get; set; }
    public Organisation? Organisation { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
