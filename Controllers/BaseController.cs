using CrmApp.Data;
using CrmApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrmApp.Controllers;

[Authorize]
public class BaseController : Controller
{
    protected readonly AppDbContext Db;
    protected readonly OrgService OrgSvc;

    public BaseController(AppDbContext db, OrgService orgSvc)
    {
        Db = db;
        OrgSvc = orgSvc;
    }

    protected int OrgId => OrgSvc.GetOrgId();
    protected bool IsAdmin => OrgSvc.IsAdmin();
}
