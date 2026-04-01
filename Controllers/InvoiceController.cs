using CrmApp.Data;
using CrmApp.Models;
using CrmApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CrmApp.Controllers;

public class InvoiceController : BaseController
{
    private readonly InvoiceService _invoiceSvc;
    public InvoiceController(AppDbContext db, OrgService orgSvc, InvoiceService invoiceSvc) : base(db, orgSvc)
    {
        _invoiceSvc = invoiceSvc;
    }

    public async Task<IActionResult> Index()
    {
        var invoices = await Db.Invoices.Include(i => i.Customer)
            .Where(i => i.OrganisationId == OrgId).OrderByDescending(i => i.CreatedAt).ToListAsync();
        return View(invoices);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Customers = new SelectList(await Db.Customers.Where(c => c.OrganisationId == OrgId).ToListAsync(), "Id", "Name");
        return View(new Invoice { DueDate = DateTime.UtcNow.AddDays(30) });
    }

    [HttpPost]
    public async Task<IActionResult> Create(Invoice model, List<string> itemDesc, List<int> itemQty, List<decimal> itemPrice)
    {
        model.OrganisationId = OrgId;
        model.InvoiceNumber  = _invoiceSvc.GenerateInvoiceNumber(OrgId);
        model.Items = itemDesc.Select((d, i) => new InvoiceItem { Description = d, Quantity = itemQty[i], UnitPrice = itemPrice[i] }).ToList();
        model.SubTotal  = model.Items.Sum(x => x.Total);
        model.TaxAmount = Math.Round(model.SubTotal * model.TaxPercent / 100, 2);
        model.Total     = model.SubTotal + model.TaxAmount;
        Db.Invoices.Add(model);
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> View(int id)
    {
        var invoice = await Db.Invoices.Include(i => i.Customer).Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == id && i.OrganisationId == OrgId);
        if (invoice == null) return NotFound();
        var org = await Db.Organisations.FindAsync(OrgId);
        ViewBag.Organisation = org;
        return View(invoice);
    }

    public async Task<IActionResult> Print(int id)
    {
        var invoice = await Db.Invoices.Include(i => i.Customer).Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == id && i.OrganisationId == OrgId);
        if (invoice == null) return NotFound();
        var org = await Db.Organisations.FindAsync(OrgId);
        ViewBag.Organisation = org;
        return View(invoice);
    }

    [HttpPost]
    public async Task<IActionResult> MarkPaid(int id)
    {
        await _invoiceSvc.MarkAsPaidAsync(id, OrgId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var invoice = await Db.Invoices.Include(i => i.Items).FirstOrDefaultAsync(i => i.Id == id && i.OrganisationId == OrgId);
        if (invoice != null) { Db.Invoices.Remove(invoice); await Db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
