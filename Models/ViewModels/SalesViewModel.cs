namespace CrmApp.Models.ViewModels;
public class SalesViewModel
{
    public decimal TotalForecast { get; set; }
    public decimal TotalWon { get; set; }
    public double WinRate { get; set; }
    public int TotalLeads { get; set; }
    public int WonLeads { get; set; }
    public int LostLeads { get; set; }
    public List<Lead> Leads { get; set; } = new();
    public List<object> MonthlyForecast { get; set; } = new();
    public List<object> LeadsBySource { get; set; } = new();
}
