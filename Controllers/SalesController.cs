using CrmApp.Data;
using CrmApp.Models.ViewModels;
using CrmApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmApp.Controllers;

public class SalesController : BaseController
{
    public SalesController(AppDbContext db, OrgService orgSvc) : base(db, orgSvc) { }

    public async Task<IActionResult> Index()
    {
        var leads = await Db.Leads.Where(l => l.OrganisationId == OrgId).ToListAsync();
        var won  = leads.Where(l => l.Status == "Won").ToList();
        var lost = leads.Where(l => l.Status == "Lost").ToList();
        var totalClosed = won.Count + lost.Count;

        var vm = new SalesViewModel
        {
            TotalLeads    = leads.Count,
            WonLeads      = won.Count,
            LostLeads     = lost.Count,
            TotalForecast = leads.Where(l => l.Status != "Lost").Sum(l => l.Value),
            TotalWon      = won.Sum(l => l.Value),
            WinRate       = totalClosed > 0 ? Math.Round((double)won.Count / totalClosed * 100, 1) : 0,
            Leads         = leads,
            LeadsBySource = leads.GroupBy(l => l.Source)
                .Select(g => (object)new { source = g.Key, count = g.Count() }).ToList(),
            MonthlyForecast = leads.Where(l => l.Status == "Won")
                .GroupBy(l => l.CreatedAt.ToString("MMM yyyy"))
                .Select(g => (object)new { month = g.Key, value = g.Sum(l => l.Value) }).ToList()
        };
        return View(vm);
    }
}
