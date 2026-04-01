using CrmApp.Data;
using CrmApp.Models;
using CrmApp.Models.ViewModels;
using CrmApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmApp.Controllers;

public class CustomerController : BaseController
{
    public CustomerController(AppDbContext db, OrgService orgSvc) : base(db, orgSvc) { }

    public async Task<IActionResult> Index()
    {
        var customers = await Db.Customers.Where(c => c.OrganisationId == OrgId).OrderByDescending(c => c.CreatedAt).ToListAsync();
        return View(customers);
    }

    public async Task<IActionResult> Detail(int id)
    {
        var customer = await Db.Customers.FirstOrDefaultAsync(c => c.Id == id && c.OrganisationId == OrgId);
        if (customer == null) return NotFound();

        var vm = new CustomerDetailViewModel
        {
            Customer = customer,
            Projects = await Db.Projects.Where(p => p.CustomerId == id && p.OrganisationId == OrgId).ToListAsync(),
            Tasks    = await Db.Tasks.Where(t => t.OrganisationId == OrgId).ToListAsync(),
            Invoices = await Db.Invoices.Where(i => i.CustomerId == id && i.OrganisationId == OrgId).OrderByDescending(i => i.CreatedAt).ToListAsync(),
        };
        return View(vm);
    }

    [HttpGet] public IActionResult Create() => View(new Customer());

    [HttpPost]
    public async Task<IActionResult> Create(Customer model)
    {
        model.OrganisationId = OrgId;
        Db.Customers.Add(model);
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var customer = await Db.Customers.FirstOrDefaultAsync(c => c.Id == id && c.OrganisationId == OrgId);
        if (customer == null) return NotFound();
        return View(customer);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Customer model)
    {
        var customer = await Db.Customers.FirstOrDefaultAsync(c => c.Id == model.Id && c.OrganisationId == OrgId);
        if (customer == null) return NotFound();
        customer.Name = model.Name; customer.Email = model.Email; customer.Mobile = model.Mobile;
        customer.Company = model.Company; customer.Address = model.Address; customer.Notes = model.Notes;
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await Db.Customers.FirstOrDefaultAsync(c => c.Id == id && c.OrganisationId == OrgId);
        if (customer != null) { Db.Customers.Remove(customer); await Db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
