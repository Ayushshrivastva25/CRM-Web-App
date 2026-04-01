using System.ComponentModel.DataAnnotations;
namespace CrmApp.Models.ViewModels;
public class AddEmployeeViewModel
{
    [Required] public string Name { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Role { get; set; } = "";
    [Required] public string Department { get; set; } = "";
    public decimal Salary { get; set; }
    [Required, MinLength(6)] public string Password { get; set; } = "";
}
