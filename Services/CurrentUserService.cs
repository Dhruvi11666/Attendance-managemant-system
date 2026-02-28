using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using AttendanceSystem.Data;
using AttendanceSystem.Models;

namespace AttendanceSystem.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContext;
    private readonly ApplicationDbContext _db;
    private ApplicationUser? _user;
    private Employee? _employee;
    private bool _loaded;

    public CurrentUserService(IHttpContextAccessor httpContext, ApplicationDbContext db)
    {
        _httpContext = httpContext;
        _db = db;
    }

    public string? UserId => _httpContext.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

    public ApplicationUser? User => _user;

    public bool IsAdmin => string.Equals(_user?.RoleName, "Admin", StringComparison.OrdinalIgnoreCase);

    public int? EmployeeId => _employee?.Id;

    public Employee? Employee => _employee;

    public async Task EnsureLoadedAsync()
    {
        if (_loaded) return;
        if (string.IsNullOrEmpty(UserId)) { _loaded = true; return; }

        _user = await _db.Users.FindAsync(UserId);
        _employee = await _db.Employees.FirstOrDefaultAsync(e => e.UserId == UserId);
        _loaded = true;
    }
}
