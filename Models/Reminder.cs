using System.ComponentModel.DataAnnotations;
namespace CrmApp.Models;
public class Reminder
{
    public int Id { get; set; }
    [Required] public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime ReminderDate { get; set; }
    public bool IsRead { get; set; } = false;
    public string CreatedByUserId { get; set; } = "";
    public AppUser? CreatedBy { get; set; }
    public int OrganisationId { get; set; }
    public Organisation? Organisation { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
