using System.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Models;
using AttendanceSystem.Data;
using AttendanceSystem.Services;

namespace AttendanceSystem.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ICurrentUserService _currentUser;
    private readonly ApplicationDbContext _db;

    public HomeController(ILogger<HomeController> logger, ICurrentUserService currentUser, ApplicationDbContext db)
    {
        _logger = logger;
        _currentUser = currentUser;
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        await _currentUser.EnsureLoadedAsync();
        if (_currentUser.UserId == null)
            return View("Landing");

        if (_currentUser.IsAdmin)
        {
            ViewBag.TotalEmployees = await _db.Employees.CountAsync(e => e.IsActive);
            ViewBag.TodayAttendance = await _db.Attendances.CountAsync(a => a.Date == DateTime.Today && a.CheckInTime != null);
            ViewBag.PendingLeaves = await _db.LeaveRequests.CountAsync(l => l.Status == "Pending");
            return View("DashboardAdmin");
        }

        ViewBag.HasCheckedIn = _currentUser.EmployeeId != null && await _db.Attendances.AnyAsync(a => a.EmployeeId == _currentUser.EmployeeId && a.Date == DateTime.Today && a.CheckInTime != null);
        ViewBag.HasCheckedOut = _currentUser.EmployeeId != null && await _db.Attendances.AnyAsync(a => a.EmployeeId == _currentUser.EmployeeId && a.Date == DateTime.Today && a.CheckOutTime != null);
        return View("DashboardEmployee");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    /// <summary>Development only: show the last password reset link (no email is sent in dev).</summary>
    public IActionResult ResetLink()
    {
        if (!HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment())
            return NotFound();
        var link = DevResetLinkStore.GetAndClear();
        if (string.IsNullOrEmpty(link))
        {
            ViewBag.Message = "No reset link requested yet. Use \"Forgot password?\" on the login page first, then return here.";
            ViewBag.Link = (string?)null;
        }
        else
        {
            if (link.StartsWith("/"))
                link = $"{Request.Scheme}://{Request.Host}{link}";
            ViewBag.Link = link;
            ViewBag.Message = "Use this link to reset your password (development only; no email was sent):";
        }
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
