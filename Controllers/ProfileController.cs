using System.Security.Claims;
using CrmApp.Data;
using CrmApp.Models;
using CrmApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmApp.Controllers;

public class ProfileController : BaseController
{
    private readonly UserManager<AppUser> _userManager;
    public ProfileController(AppDbContext db, OrgService orgSvc, UserManager<AppUser> um) : base(db, orgSvc)
    {
        _userManager = um;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var user = await _userManager.FindByIdAsync(userId);
        var org  = await Db.Organisations.FindAsync(OrgId);
        ViewBag.Organisation = org;
        return View(user);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateName(string fullName)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var user = await _userManager.FindByIdAsync(userId);
        if (user != null) { user.FullName = fullName; await _userManager.UpdateAsync(user); }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var user = await _userManager.FindByIdAsync(userId);
        if (user != null)
        {
            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (!result.Succeeded)
                TempData["Error"] = string.Join(", ", result.Errors.Select(e => e.Description));
            else
                TempData["Success"] = "Password changed successfully.";
        }
        return RedirectToAction(nameof(Index));
    }
}
