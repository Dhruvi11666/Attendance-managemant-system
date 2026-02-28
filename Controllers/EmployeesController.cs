using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Models;
using AttendanceSystem.Services;

namespace AttendanceSystem.Controllers;

[Authorize]
public class EmployeesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICurrentUserService _currentUser;

    public EmployeesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, ICurrentUserService currentUser)
    {
        _db = db;
        _userManager = userManager;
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
        var list = await _db.Employees.Include(e => e.User).OrderBy(e => e.FullName).ToListAsync();
        return View(list);
    }

    public async Task<IActionResult> Create()
    {
        if (!await EnsureAdminAsync()) return Forbid();
        return View(new EmployeeCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmployeeCreateViewModel model)
    {
        if (!await EnsureAdminAsync()) return Forbid();
        if (await _userManager.FindByEmailAsync(model.Email) != null)
        {
            ModelState.AddModelError("Email", "An account with this email already exists.");
        }
        if (ModelState.IsValid)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                RoleName = "Employee",
                EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors)
                    ModelState.AddModelError("", e.Description);
                return View(model);
            }
            var emp = new Employee
            {
                UserId = user.Id,
                FullName = model.FullName,
                Department = model.Department ?? "",
                Designation = model.Designation ?? "",
                Phone = model.Phone,
                JoinDate = model.JoinDate,
                QrCode = Guid.NewGuid().ToString("N"),
                IsActive = true
            };
            _db.Employees.Add(emp);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Employee added successfully.";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        if (!await EnsureAdminAsync()) return Forbid();
        var emp = await _db.Employees.FindAsync(id);
        if (emp == null) return NotFound();
        var vm = new EmployeeEditViewModel
        {
            Id = emp.Id,
            FullName = emp.FullName,
            Department = emp.Department,
            Designation = emp.Designation,
            Phone = emp.Phone,
            JoinDate = emp.JoinDate,
            IsActive = emp.IsActive
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EmployeeEditViewModel model)
    {
        if (!await EnsureAdminAsync()) return Forbid();
        if (id != model.Id) return BadRequest();
        var emp = await _db.Employees.FindAsync(id);
        if (emp == null) return NotFound();
        emp.FullName = model.FullName;
        emp.Department = model.Department ?? "";
        emp.Designation = model.Designation ?? "";
        emp.Phone = model.Phone;
        emp.JoinDate = model.JoinDate;
        emp.IsActive = model.IsActive;
        emp.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        TempData["Message"] = "Employee updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await EnsureAdminAsync()) return Forbid();
        var emp = await _db.Employees.FindAsync(id);
        if (emp == null) return NotFound();
        emp.IsActive = false;
        emp.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        TempData["Message"] = "Employee deactivated.";
        return RedirectToAction(nameof(Index));
    }
}

public class EmployeeCreateViewModel
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string FullName { get; set; } = "";
    public string? Department { get; set; }
    public string? Designation { get; set; }
    public string? Phone { get; set; }
    public DateTime JoinDate { get; set; } = DateTime.Today;
}

public class EmployeeEditViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string? Department { get; set; }
    public string? Designation { get; set; }
    public string? Phone { get; set; }
    public DateTime JoinDate { get; set; }
    public bool IsActive { get; set; } = true;
}
