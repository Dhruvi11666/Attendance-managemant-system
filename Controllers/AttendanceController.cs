using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Services;

namespace AttendanceSystem.Controllers;

[Authorize]
public class AttendanceController : Controller
{
    private readonly ICurrentUserService _currentUser;
    private readonly IAttendanceService _attendanceService;
    private readonly IEnsureEmployeeService _ensureEmployee;
    private readonly ApplicationDbContext _db;

    public AttendanceController(ICurrentUserService currentUser, IAttendanceService attendanceService, IEnsureEmployeeService ensureEmployee, ApplicationDbContext db)
    {
        _currentUser = currentUser;
        _attendanceService = attendanceService;
        _ensureEmployee = ensureEmployee;
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var emp = await _ensureEmployee.EnsureEmployeeForCurrentUserAsync();
        if (emp == null)
        {
            TempData["Error"] = "No employee profile linked to your account.";
            return RedirectToAction("Index", "Home");
        }
        var hasCheckIn = await _attendanceService.HasCheckedInTodayAsync(emp.Id);
        var hasCheckOut = await _attendanceService.HasCheckedOutTodayAsync(emp.Id);
        ViewBag.HasCheckIn = hasCheckIn;
        ViewBag.HasCheckOut = hasCheckOut;
        ViewBag.EmployeeName = emp.FullName;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(string method = "Manual")
    {
        var emp = await _ensureEmployee.EnsureEmployeeForCurrentUserAsync();
        if (emp == null) return Forbid();
        var ok = await _attendanceService.CheckInAsync(emp.Id, method);
        if (ok)
            TempData["Message"] = "Check-in recorded successfully.";
        else
            TempData["Error"] = "You have already checked in today.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOut()
    {
        var emp = await _ensureEmployee.EnsureEmployeeForCurrentUserAsync();
        if (emp == null) return Forbid();
        var ok = await _attendanceService.CheckOutAsync(emp.Id);
        if (ok)
            TempData["Message"] = "Check-out recorded successfully.";
        else
            TempData["Error"] = "No check-in found for today or already checked out.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> MyAttendance()
    {
        var emp = await _ensureEmployee.EnsureEmployeeForCurrentUserAsync();
        if (emp == null) return Forbid();
        var list = await _db.Attendances
            .Where(a => a.EmployeeId == emp.Id)
            .OrderByDescending(a => a.Date)
            .Take(60)
            .ToListAsync();
        return View(list);
    }

    public async Task<IActionResult> All()
    {
        await _currentUser.EnsureLoadedAsync();
        if (!_currentUser.IsAdmin) return Forbid();
        var date = DateTime.Today;
        if (Request.Query.TryGetValue("date", out var d) && DateTime.TryParse(d, out var parsed))
            date = parsed.Date;
        ViewBag.Date = date;
        var list = await _db.Attendances
            .Include(a => a.Employee)
            .Where(a => a.Date == date)
            .OrderBy(a => a.Employee!.FullName)
            .ToListAsync();
        return View(list);
    }
}
