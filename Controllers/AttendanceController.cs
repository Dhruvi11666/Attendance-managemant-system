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
    private readonly ApplicationDbContext _db;

    public AttendanceController(ICurrentUserService currentUser, IAttendanceService attendanceService, ApplicationDbContext db)
    {
        _currentUser = currentUser;
        _attendanceService = attendanceService;
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        await _currentUser.EnsureLoadedAsync();
        if (_currentUser.EmployeeId == null)
        {
            TempData["Error"] = "No employee profile linked to your account.";
            return RedirectToAction("Index", "Home");
        }
        var hasCheckIn = await _attendanceService.HasCheckedInTodayAsync(_currentUser.EmployeeId.Value);
        var hasCheckOut = await _attendanceService.HasCheckedOutTodayAsync(_currentUser.EmployeeId.Value);
        ViewBag.HasCheckIn = hasCheckIn;
        ViewBag.HasCheckOut = hasCheckOut;
        ViewBag.EmployeeName = _currentUser.Employee?.FullName;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(string method = "Manual")
    {
        await _currentUser.EnsureLoadedAsync();
        if (_currentUser.EmployeeId == null) return Forbid();
        var ok = await _attendanceService.CheckInAsync(_currentUser.EmployeeId.Value, method);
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
        await _currentUser.EnsureLoadedAsync();
        if (_currentUser.EmployeeId == null) return Forbid();
        var ok = await _attendanceService.CheckOutAsync(_currentUser.EmployeeId.Value);
        if (ok)
            TempData["Message"] = "Check-out recorded successfully.";
        else
            TempData["Error"] = "No check-in found for today or already checked out.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> MyAttendance()
    {
        await _currentUser.EnsureLoadedAsync();
        if (_currentUser.EmployeeId == null) return Forbid();
        var list = await _db.Attendances
            .Where(a => a.EmployeeId == _currentUser.EmployeeId)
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
