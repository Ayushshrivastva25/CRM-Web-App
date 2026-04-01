namespace CrmApp.Models.ViewModels;
public class DashboardViewModel
{
    public int TotalCustomers { get; set; }
    public int TotalLeads { get; set; }
    public int OngoingProjects { get; set; }
    public int PendingTasks { get; set; }
    public decimal TotalEarned { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal SalesForecast { get; set; }
    public double WinRate { get; set; }
    public List<Reminder> UpcomingReminders { get; set; } = new();
    public List<Transaction> RecentTransactions { get; set; } = new();
    public List<Lead> RecentLeads { get; set; } = new();
    public List<object> MonthlyEarnings { get; set; } = new();
}
