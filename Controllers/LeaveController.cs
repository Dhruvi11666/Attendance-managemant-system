using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Models;
using AttendanceSystem.Services;

namespace AttendanceSystem.Controllers;

[Authorize]
public class LeaveController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IEnsureEmployeeService _ensureEmployee;

    public LeaveController(ApplicationDbContext db, ICurrentUserService currentUser, IEnsureEmployeeService ensureEmployee)
    {
        _db = db;
        _currentUser = currentUser;
        _ensureEmployee = ensureEmployee;
    }

    private async Task<bool> EnsureAdminAsync()
    {
        await _currentUser.EnsureLoadedAsync();
        return _currentUser.IsAdmin;
    }

    public async Task<IActionResult> Index()
    {
        if (!await EnsureAdminAsync()) return Forbid();
        var list = await _db.LeaveRequests
            .Include(l => l.Employee)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();
        return View(list);
    }

    public async Task<IActionResult> MyLeaves()
    {
        var emp = await _ensureEmployee.EnsureEmployeeForCurrentUserAsync();
        if (emp == null) return Forbid();
        var list = await _db.LeaveRequests
            .Where(l => l.EmployeeId == emp.Id)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();
        return View(list);
    }

    public async Task<IActionResult> Create()
    {
        var emp = await _ensureEmployee.EnsureEmployeeForCurrentUserAsync();
        if (emp == null) return Forbid();
        return View(new LeaveCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LeaveCreateViewModel model)
    {
        var emp = await _ensureEmployee.EnsureEmployeeForCurrentUserAsync();
        if (emp == null) return Forbid();
        if (model.EndDate < model.StartDate)
            ModelState.AddModelError("", "End date must be on or after start date.");
        if (ModelState.IsValid)
        {
            _db.LeaveRequests.Add(new LeaveRequest
            {
                EmployeeId = emp.Id,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                LeaveType = model.LeaveType ?? "Casual",
                Reason = model.Reason,
                Status = "Pending"
            });
            await _db.SaveChangesAsync();
            TempData["Message"] = "Leave request submitted.";
            return RedirectToAction(nameof(MyLeaves));
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        if (!await EnsureAdminAsync()) return Forbid();
        var leave = await _db.LeaveRequests.FindAsync(id);
        if (leave == null) return NotFound();
        leave.Status = "Approved";
        leave.ApprovedByUserId = _currentUser.UserId;
        leave.ApprovedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        TempData["Message"] = "Leave approved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? remarks)
    {
        if (!await EnsureAdminAsync()) return Forbid();
        var leave = await _db.LeaveRequests.FindAsync(id);
        if (leave == null) return NotFound();
        leave.Status = "Rejected";
        leave.ApprovedByUserId = _currentUser.UserId;
        leave.ApprovedAt = DateTime.UtcNow;
        leave.AdminRemarks = remarks;
        await _db.SaveChangesAsync();
        TempData["Message"] = "Leave rejected.";
        return RedirectToAction(nameof(Index));
    }
}

public class LeaveCreateViewModel
{
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today;
    public string LeaveType { get; set; } = "Casual";
    public string? Reason { get; set; }
}
