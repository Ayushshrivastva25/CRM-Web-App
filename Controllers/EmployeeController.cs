using CrmApp.Data;
using CrmApp.Models;
using CrmApp.Models.ViewModels;
using CrmApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmApp.Controllers;

public class EmployeeController : BaseController
{
    private readonly UserManager<AppUser> _userManager;
    public EmployeeController(AppDbContext db, OrgService orgSvc, UserManager<AppUser> um) : base(db, orgSvc)
    {
        _userManager = um;
    }

    public async Task<IActionResult> Index()
    {
        if (!IsAdmin) return Forbid();
        var employees = await Db.Employees.Where(e => e.OrganisationId == OrgId).ToListAsync();
        return View(employees);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!IsAdmin) return Forbid();
        return View(new AddEmployeeViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(AddEmployeeViewModel model)
    {
        if (!IsAdmin) return Forbid();
        if (!ModelState.IsValid) return View(model);

        var count = await Db.Employees.CountAsync(e => e.OrganisationId == OrgId);
        if (count >= 5) { ModelState.AddModelError("", "Maximum 5 employees per organisation."); return View(model); }

        var user = new AppUser
        {
            FullName = model.Name, Email = model.Email, UserName = model.Email,
            Role = "Employee", OrganisationId = OrgId
        };
        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded) { foreach (var e in result.Errors) ModelState.AddModelError("", e.Description); return View(model); }

        var emp = new Employee
        {
            Name = model.Name, Email = model.Email, Role = model.Role,
            Department = model.Department, Salary = model.Salary,
            EmployeeCode = $"EMP-{OrgId:D3}-{(count + 1):D3}",
            LinkedUserId = user.Id, OrganisationId = OrgId
        };
        Db.Employees.Add(emp);
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (!IsAdmin) return Forbid();
        var emp = await Db.Employees.FirstOrDefaultAsync(e => e.Id == id && e.OrganisationId == OrgId);
        if (emp == null) return NotFound();
        return View(emp);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Employee model)
    {
        if (!IsAdmin) return Forbid();
        var emp = await Db.Employees.FirstOrDefaultAsync(e => e.Id == model.Id && e.OrganisationId == OrgId);
        if (emp == null) return NotFound();
        emp.Name = model.Name; emp.Role = model.Role;
        emp.Department = model.Department; emp.Salary = model.Salary;
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (!IsAdmin) return Forbid();
        var emp = await Db.Employees.FirstOrDefaultAsync(e => e.Id == id && e.OrganisationId == OrgId);
        if (emp != null)
        {
            if (emp.LinkedUserId != null)
            {
                var user = await _userManager.FindByIdAsync(emp.LinkedUserId);
                if (user != null) await _userManager.DeleteAsync(user);
            }
            Db.Employees.Remove(emp);
            await Db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
