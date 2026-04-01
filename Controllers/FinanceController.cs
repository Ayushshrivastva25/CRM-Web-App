using CrmApp.Data;
using CrmApp.Models;
using CrmApp.Models.ViewModels;
using CrmApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmApp.Controllers;

public class FinanceController : BaseController
{
    public FinanceController(AppDbContext db, OrgService orgSvc) : base(db, orgSvc) { }

    public async Task<IActionResult> Index()
    {
        var txs = await Db.Transactions.Where(t => t.OrganisationId == OrgId).OrderByDescending(t => t.Date).ToListAsync();
        var earned = txs.Where(t => t.Type == "Earn").Sum(t => t.Amount);
        var spent  = txs.Where(t => t.Type == "Spend").Sum(t => t.Amount);

        var vm = new FinanceViewModel
        {
            TotalEarned  = earned,
            TotalSpent   = spent,
            NetBalance   = earned - spent,
            Transactions = txs,
        };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> AddTransaction(Transaction model)
    {
        model.OrganisationId = OrgId;
        model.Date = DateTime.UtcNow;
        Db.Transactions.Add(model);
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteTransaction(int id)
    {
        var tx = await Db.Transactions.FirstOrDefaultAsync(t => t.Id == id && t.OrganisationId == OrgId);
        if (tx != null) { Db.Transactions.Remove(tx); await Db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
