using System.Security.Claims;
using CrmApp.Data;
using Microsoft.EntityFrameworkCore;

namespace CrmApp.Services;

public class OrgService
{
    private readonly AppDbContext _db;
    private readonly IHttpContextAccessor _http;

    public OrgService(AppDbContext db, IHttpContextAccessor http)
    {
        _db = db;
        _http = http;
    }

    public int GetOrgId()
    {
        var claim = _http.HttpContext?.User?.FindFirst("OrgId");
        return claim != null ? int.Parse(claim.Value) : 0;
    }

    public string GetUserRole()
    {
        return _http.HttpContext?.User?.FindFirst("Role")?.Value ?? "Employee";
    }

    public bool IsAdmin() => GetUserRole() == "Admin";
}
