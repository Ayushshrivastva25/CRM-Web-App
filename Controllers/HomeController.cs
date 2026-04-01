using CrmApp.Data;
using CrmApp.Models.ViewModels;
using CrmApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmApp.Controllers;

public class HomeController : BaseController
{
    public HomeController(AppDbContext db, OrgService orgSvc) : base(db, orgSvc) { }

    public async Task<IActionResult> Index()
    {
        var orgId = OrgId;
        var now = DateTime.UtcNow;

        var wonLeads = await Db.Leads.Where(l => l.OrganisationId == orgId && l.Status == "Won").ToListAsync();
        var allLeads  = await Db.Leads.CountAsync(l => l.OrganisationId == orgId);
        var lostLeads = await Db.Leads.CountAsync(l => l.OrganisationId == orgId && l.Status == "Lost");

        var earnTx = await Db.Transactions.Where(t => t.OrganisationId == orgId && t.Type == "Earn").SumAsync(t => (decimal?)t.Amount) ?? 0;
        var spendTx = await Db.Transactions.Where(t => t.OrganisationId == orgId && t.Type == "Spend").SumAsync(t => (decimal?)t.Amount) ?? 0;

        var totalClosed = wonLeads.Count + lostLeads;
        var winRate = totalClosed > 0 ? Math.Round((double)wonLeads.Count / totalClosed * 100, 1) : 0;

        var vm = new DashboardViewModel
        {
            TotalCustomers  = await Db.Customers.CountAsync(c => c.OrganisationId == orgId),
            TotalLeads      = allLeads,
            OngoingProjects = await Db.Projects.CountAsync(p => p.OrganisationId == orgId && p.Status == "Ongoing"),
            PendingTasks    = await Db.Tasks.CountAsync(t => t.OrganisationId == orgId && t.Status != "Done"),
            TotalEarned     = earnTx,
            TotalSpent      = spendTx,
            SalesForecast   = wonLeads.Sum(l => l.Value),
            WinRate         = winRate,
            UpcomingReminders  = await Db.Reminders.Where(r => r.OrganisationId == orgId && !r.IsRead && r.ReminderDate >= now).OrderBy(r => r.ReminderDate).Take(5).ToListAsync(),
            RecentTransactions = await Db.Transactions.Where(t => t.OrganisationId == orgId).OrderByDescending(t => t.Date).Take(5).ToListAsync(),
            RecentLeads        = await Db.Leads.Where(l => l.OrganisationId == orgId).OrderByDescending(l => l.CreatedAt).Take(5).ToListAsync(),
        };
        return View(vm);
    }
}
