using CrmApp.Data;
using CrmApp.Models;
using CrmApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CrmApp.Controllers;

public class TaskController : BaseController
{
    public TaskController(AppDbContext db, OrgService orgSvc) : base(db, orgSvc) { }

    public async Task<IActionResult> Index()
    {
        var tasks = await Db.Tasks.Include(t => t.Project).Include(t => t.AssignedTo)
            .Where(t => t.OrganisationId == OrgId).OrderByDescending(t => t.CreatedAt).ToListAsync();
        return View(tasks);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Projects = new SelectList(await Db.Projects.Where(p => p.OrganisationId == OrgId).ToListAsync(), "Id", "Name");
        ViewBag.Users = new SelectList(await Db.Users.Where(u => u.OrganisationId == OrgId).ToListAsync(), "Id", "FullName");
        return View(new TaskItem());
    }

    [HttpPost]
    public async Task<IActionResult> Create(TaskItem model)
    {
        model.OrganisationId = OrgId;
        Db.Tasks.Add(model);
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await Db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.OrganisationId == OrgId);
        if (task == null) return NotFound();
        ViewBag.Projects = new SelectList(await Db.Projects.Where(p => p.OrganisationId == OrgId).ToListAsync(), "Id", "Name");
        ViewBag.Users = new SelectList(await Db.Users.Where(u => u.OrganisationId == OrgId).ToListAsync(), "Id", "FullName");
        return View(task);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(TaskItem model)
    {
        var task = await Db.Tasks.FirstOrDefaultAsync(t => t.Id == model.Id && t.OrganisationId == OrgId);
        if (task == null) return NotFound();
        task.Name = model.Name; task.Description = model.Description;
        task.DueDate = model.DueDate; task.Status = model.Status;
        task.ProjectId = model.ProjectId; task.AssignedToUserId = model.AssignedToUserId;
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var task = await Db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.OrganisationId == OrgId);
        if (task != null) { task.Status = status; await Db.SaveChangesAsync(); }
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await Db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.OrganisationId == OrgId);
        if (task != null) { Db.Tasks.Remove(task); await Db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
