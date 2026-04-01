using CrmApp.Data;
using CrmApp.Models;
using CrmApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmApp.Controllers;

public class LeadController : BaseController
{
    public LeadController(AppDbContext db, OrgService orgSvc) : base(db, orgSvc) { }

    public async Task<IActionResult> Index()
    {
        var leads = await Db.Leads.Where(l => l.OrganisationId == OrgId).OrderByDescending(l => l.CreatedAt).ToListAsync();
        return View(leads);
    }

    [HttpGet] public IActionResult Create() => View(new Lead());

    [HttpPost]
    public async Task<IActionResult> Create(Lead model)
    {
        model.OrganisationId = OrgId;
        Db.Leads.Add(model);
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var lead = await Db.Leads.FirstOrDefaultAsync(l => l.Id == id && l.OrganisationId == OrgId);
        if (lead == null) return NotFound();
        return View(lead);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Lead model)
    {
        var lead = await Db.Leads.FirstOrDefaultAsync(l => l.Id == model.Id && l.OrganisationId == OrgId);
        if (lead == null) return NotFound();
        lead.Name = model.Name; lead.Email = model.Email; lead.Mobile = model.Mobile;
        lead.Source = model.Source; lead.Value = model.Value; lead.Status = model.Status;
        lead.Notes = model.Notes; lead.UpdatedAt = DateTime.UtcNow;
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var lead = await Db.Leads.FirstOrDefaultAsync(l => l.Id == id && l.OrganisationId == OrgId);
        if (lead != null) { Db.Leads.Remove(lead); await Db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Convert(int id)
    {
        var lead = await Db.Leads.FirstOrDefaultAsync(l => l.Id == id && l.OrganisationId == OrgId);
        if (lead == null) return NotFound();

        var customer = new Customer
        {
            Name = lead.Name, Email = lead.Email, Mobile = lead.Mobile,
            OrganisationId = OrgId, Notes = $"Converted from lead on {DateTime.UtcNow:d}"
        };
        Db.Customers.Add(customer);
        lead.Status = "Won";
        lead.UpdatedAt = DateTime.UtcNow;
        await Db.SaveChangesAsync();
        lead.ConvertedCustomerId = customer.Id;
        await Db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
