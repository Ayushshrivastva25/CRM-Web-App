namespace CrmApp.Models.ViewModels;
public class FinanceViewModel
{
    public decimal TotalEarned { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal NetBalance { get; set; }
    public List<Transaction> Transactions { get; set; } = new();
    public List<object> MonthlyData { get; set; } = new();
}
