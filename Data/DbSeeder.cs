using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Models;

namespace AttendanceSystem.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.MigrateAsync();

        if (await userManager.Users.AnyAsync())
            return;

        var admin = new ApplicationUser
        {
            UserName = "admin@attendance.com",
            Email = "admin@attendance.com",
            FullName = "System Admin",
            RoleName = "Admin",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(admin, "Admin@123");

        var emp1User = new ApplicationUser
        {
            UserName = "john@attendance.com",
            Email = "john@attendance.com",
            FullName = "John Doe",
            RoleName = "Employee",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(emp1User, "Employee@1");

        var emp2User = new ApplicationUser
        {
            UserName = "jane@attendance.com",
            Email = "jane@attendance.com",
            FullName = "Jane Smith",
            RoleName = "Employee",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(emp2User, "Employee@1");

        var e1 = new Employee
        {
            UserId = emp1User.Id,
            FullName = "John Doe",
            Department = "IT",
            Designation = "Developer",
            Phone = "111-222-3333",
            JoinDate = new DateTime(2024, 1, 15),
            QrCode = Guid.NewGuid().ToString("N"),
            IsActive = true
        };
        var e2 = new Employee
        {
            UserId = emp2User.Id,
            FullName = "Jane Smith",
            Department = "HR",
            Designation = "HR Manager",
            Phone = "444-555-6666",
            JoinDate = new DateTime(2024, 2, 1),
            QrCode = Guid.NewGuid().ToString("N"),
            IsActive = true
        };
        db.Employees.AddRange(e1, e2);
        await db.SaveChangesAsync();

        db.SalaryStructures.AddRange(
            new SalaryStructure { EmployeeId = e1.Id, MonthlySalary = 60000, WorkingDaysPerMonth = 22, HourlyRate = 340 },
            new SalaryStructure { EmployeeId = e2.Id, MonthlySalary = 70000, WorkingDaysPerMonth = 22, HourlyRate = 398 }
        );

        db.SystemSettings.AddRange(
            new SystemSettings { Key = "DefaultWorkingDaysPerMonth", Value = "22" },
            new SystemSettings { Key = "StandardWorkingHoursPerDay", Value = "8" }
        );

        var today = DateTime.Today;
        db.Attendances.Add(new Attendance
        {
            EmployeeId = e1.Id,
            Date = today,
            CheckInTime = new TimeSpan(9, 0, 0),
            CheckOutTime = new TimeSpan(18, 30, 0),
            CheckInMethod = "Manual",
            CheckOutMethod = "Manual"
        });
        await db.SaveChangesAsync();
    }

    /// <summary>Generate payroll for current month if not already generated (so employees see at least one slip).</summary>
    public static async Task EnsureCurrentMonthPayrollAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var salaryService = scope.ServiceProvider.GetRequiredService<AttendanceSystem.Services.ISalaryCalculationService>();
        var today = DateTime.Today;
        var hasSlips = await db.SalarySlips.AnyAsync(s => s.Year == today.Year && s.Month == today.Month);
        if (!hasSlips && await db.Employees.AnyAsync(e => e.IsActive))
        {
            await salaryService.GeneratePayrollForMonthAsync(today.Year, today.Month);
        }
    }
}
