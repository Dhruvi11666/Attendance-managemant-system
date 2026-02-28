using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Models;
using AttendanceSystem.Services;

namespace AttendanceSystem.Controllers;

[Authorize]
public class SalaryStructureController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public SalaryStructureController(ApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    private async Task<bool> EnsureAdminAsync()
    {
        await _currentUser.EnsureLoadedAsync();
        return _currentUser.IsAdmin;
    }

    public async Task<IActionResult> Index()
    {
        if (!await EnsureAdminAsync()) return Forbid();
        var list = await _db.Employees.Where(e => e.IsActive)
            .Include(e => e.SalaryStructures)
            .OrderBy(e => e.FullName)
            .ToListAsync();
        return View(list);
    }

    public async Task<IActionResult> Edit(int id)
    {
        if (!await EnsureAdminAsync()) return Forbid();
        var emp = await _db.Employees.FindAsync(id);
        if (emp == null) return NotFound();
        var s = await _db.SalaryStructures.Where(x => x.EmployeeId == id).OrderByDescending(x => x.EffectiveFrom).FirstOrDefaultAsync();
        var vm = new SalaryStructureEditViewModel
        {
            EmployeeId = id,
            EmployeeName = emp.FullName,
            MonthlySalary = s?.MonthlySalary ?? 0,
            WorkingDaysPerMonth = s?.WorkingDaysPerMonth ?? 22,
            HourlyRate = s?.HourlyRate ?? 0
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SalaryStructureEditViewModel model)
    {
        if (!await EnsureAdminAsync()) return Forbid();
        if (id != model.EmployeeId) return BadRequest();
        var existing = await _db.SalaryStructures.Where(s => s.EmployeeId == id).OrderByDescending(s => s.EffectiveFrom).FirstOrDefaultAsync();
        if (existing != null && existing.MonthlySalary == model.MonthlySalary && existing.WorkingDaysPerMonth == model.WorkingDaysPerMonth && existing.HourlyRate == model.HourlyRate)
        {
            TempData["Message"] = "No changes made.";
            return RedirectToAction(nameof(Index));
        }
        if (existing != null)
            existing.EffectiveTo = DateTime.Today.AddDays(-1);
        _db.SalaryStructures.Add(new SalaryStructure
        {
            EmployeeId = id,
            MonthlySalary = model.MonthlySalary,
            WorkingDaysPerMonth = model.WorkingDaysPerMonth,
            HourlyRate = model.HourlyRate,
            EffectiveFrom = DateTime.Today
        });
        await _db.SaveChangesAsync();
        TempData["Message"] = "Salary structure updated.";
        return RedirectToAction(nameof(Index));
    }
}

public class SalaryStructureEditViewModel
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public decimal MonthlySalary { get; set; }
    public int WorkingDaysPerMonth { get; set; } = 22;
    public decimal HourlyRate { get; set; }
}
