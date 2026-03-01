using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Services;

namespace AttendanceSystem.Controllers;

[Authorize]
public class PayrollController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IEnsureEmployeeService _ensureEmployee;
    private readonly ISalaryCalculationService _salaryService;

    public PayrollController(ApplicationDbContext db, ICurrentUserService currentUser, IEnsureEmployeeService ensureEmployee, ISalaryCalculationService salaryService)
    {
        _db = db;
        _currentUser = currentUser;
        _ensureEmployee = ensureEmployee;
        _salaryService = salaryService;
    }

    private async Task<bool> EnsureAdminAsync()
    {
        await _currentUser.EnsureLoadedAsync();
        return _currentUser.IsAdmin;
    }

    public async Task<IActionResult> Index()
    {
        if (!await EnsureAdminAsync()) return Forbid();
        var year = DateTime.Today.Year;
        var month = DateTime.Today.Month;
        if (Request.Query.TryGetValue("year", out var y)) int.TryParse(y, out year);
        if (Request.Query.TryGetValue("month", out var m)) int.TryParse(m, out month);
        ViewBag.Year = year;
        ViewBag.Month = month;
        var slips = await _db.SalarySlips
            .Include(s => s.Employee)
            .Where(s => s.Year == year && s.Month == month)
            .OrderBy(s => s.Employee!.FullName)
            .ToListAsync();
        return View(slips);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate(int year, int month)
    {
        if (!await EnsureAdminAsync()) return Forbid();
        await _salaryService.GeneratePayrollForMonthAsync(year, month);
        TempData["Message"] = $"Payroll generated for {month}/{year}.";
        return RedirectToAction(nameof(Index), new { year, month });
    }

    public async Task<IActionResult> MySlips()
    {
        var emp = await _ensureEmployee.EnsureEmployeeForCurrentUserAsync();
        if (emp == null) return Forbid();
        var list = await _db.SalarySlips
            .Where(s => s.EmployeeId == emp.Id)
            .OrderByDescending(s => s.Year)
            .ThenByDescending(s => s.Month)
            .Take(24)
            .ToListAsync();
        return View(list);
    }
}
