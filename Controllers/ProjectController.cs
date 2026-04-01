using CrmApp.Data;
using CrmApp.Models;
using CrmApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CrmApp.Controllers;

public class ProjectController : BaseController
{
    public ProjectController(AppDbContext db, OrgService orgSvc) : base(db, orgSvc) { }

    public async Task<IActionResult> Index()
    {
        var projects = await Db.Projects.Include(p => p.Customer).Include(p => p.Tasks)
            .Where(p => p.OrganisationId == OrgId).OrderByDescending(p => p.CreatedAt).ToListAsync();
        return View(projects);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Customers = new SelectList(await Db.Customers.Where(c => c.OrganisationId == OrgId).ToListAsync(), "Id", "Name");
        return View(new Project());
    }

    [HttpPost]
    public async Task<IActionResult> Create(Project model)
    {
        model.OrganisationId = OrgId;
        Db.Projects.Add(model);
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var project = await Db.Projects.Include(p => p.Tasks).FirstOrDefaultAsync(p => p.Id == id && p.OrganisationId == OrgId);
        if (project == null) return NotFound();
        ViewBag.Customers = new SelectList(await Db.Customers.Where(c => c.OrganisationId == OrgId).ToListAsync(), "Id", "Name");
        return View(project);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Project model)
    {
        var project = await Db.Projects.FirstOrDefaultAsync(p => p.Id == model.Id && p.OrganisationId == OrgId);
        if (project == null) return NotFound();
        project.Name = model.Name; project.Description = model.Description;
        project.DueDate = model.DueDate; project.Status = model.Status;
        project.CustomerId = model.CustomerId;
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var project = await Db.Projects.FirstOrDefaultAsync(p => p.Id == id && p.OrganisationId == OrgId);
        if (project != null) { project.Status = status; await Db.SaveChangesAsync(); }
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await Db.Projects.FirstOrDefaultAsync(p => p.Id == id && p.OrganisationId == OrgId);
        if (project != null) { Db.Projects.Remove(project); await Db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
