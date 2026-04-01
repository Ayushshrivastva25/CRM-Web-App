using System.Security.Claims;
using CrmApp.Data;
using CrmApp.Models;
using CrmApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmApp.Controllers;

public class ReminderController : BaseController
{
    public ReminderController(AppDbContext db, OrgService orgSvc) : base(db, orgSvc) { }

    public async Task<IActionResult> Index()
    {
        var reminders = await Db.Reminders.Where(r => r.OrganisationId == OrgId).OrderBy(r => r.ReminderDate).ToListAsync();
        return View(reminders);
    }

    [HttpGet] public IActionResult Create() => View(new Reminder());

    [HttpPost]
    public async Task<IActionResult> Create(Reminder model)
    {
        model.OrganisationId = OrgId;
        model.CreatedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        Db.Reminders.Add(model);
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> MarkRead(int id)
    {
        var r = await Db.Reminders.FirstOrDefaultAsync(r => r.Id == id && r.OrganisationId == OrgId);
        if (r != null) { r.IsRead = true; await Db.SaveChangesAsync(); }
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await Db.Reminders.FirstOrDefaultAsync(r => r.Id == id && r.OrganisationId == OrgId);
        if (r != null) { Db.Reminders.Remove(r); await Db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetUnread()
    {
        var reminders = await Db.Reminders
            .Where(r => r.OrganisationId == OrgId && !r.IsRead && r.ReminderDate <= DateTime.UtcNow.AddMinutes(5))
            .Select(r => new { r.Id, r.Title, r.Description, r.ReminderDate })
            .ToListAsync();
        return Json(reminders);
    }
}
