using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Models;

namespace AttendanceSystem.Services;

public class EnsureEmployeeService : IEnsureEmployeeService
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public EnsureEmployeeService(ApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<Employee?> EnsureEmployeeForCurrentUserAsync()
    {
        await _currentUser.EnsureLoadedAsync();
        if (_currentUser.EmployeeId != null)
        {
            var existing = await _db.Employees.FindAsync(_currentUser.EmployeeId);
            if (existing != null) return existing;
        }
        if (string.IsNullOrEmpty(_currentUser.UserId) || _currentUser.User == null) return null;
        var user = _currentUser.User;
        var newEmp = new Employee
        {
            UserId = user.Id,
            FullName = string.IsNullOrWhiteSpace(user.FullName) ? (user.Email ?? user.UserName ?? "Employee") : user.FullName,
            Department = "",
            Designation = "Employee",
            JoinDate = DateTime.Today,
            QrCode = Guid.NewGuid().ToString("N"),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        _db.Employees.Add(newEmp);
        if (!string.Equals(user.RoleName, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            user.RoleName = "Employee";
            _db.Users.Update(user);
        }
        await _db.SaveChangesAsync();
        return newEmp;
    }
}
