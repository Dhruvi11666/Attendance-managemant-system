using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Models;

namespace AttendanceSystem.Services;

public class SalaryCalculationService : ISalaryCalculationService
{
    private const int StandardWorkingHoursPerDay = 8;
    private readonly ApplicationDbContext _db;

    public SalaryCalculationService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<SalaryCalculationResult> CalculateForEmployeeAsync(int employeeId, int year, int month)
    {
        var structure = await _db.SalaryStructures
            .Where(s => s.EmployeeId == employeeId && s.EffectiveFrom <= new DateTime(year, month, 1) && (s.EffectiveTo == null || s.EffectiveTo >= new DateTime(year, month, 1)))
            .OrderByDescending(s => s.EffectiveFrom)
            .FirstOrDefaultAsync();

        if (structure == null)
            return new SalaryCalculationResult();

        int workingDays = structure.WorkingDaysPerMonth;
        decimal monthlySalary = structure.MonthlySalary;
        decimal salaryPerDay = workingDays > 0 ? monthlySalary / workingDays : 0;

        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1).AddDays(-1);

        var presentDays = await _db.Attendances
            .Where(a => a.EmployeeId == employeeId && a.Date >= start && a.Date <= end && a.CheckInTime != null)
            .CountAsync();

        var approvedLeaves = await _db.LeaveRequests
            .Where(l => l.EmployeeId == employeeId && l.Status == "Approved" && l.StartDate <= end && l.EndDate >= start)
            .Select(l => new { l.StartDate, l.EndDate })
            .ToListAsync();

        int approvedLeaveDays = 0;
        foreach (var l in approvedLeaves)
        {
            var from = l.StartDate < start ? start : l.StartDate;
            var to = l.EndDate > end ? end : l.EndDate;
            approvedLeaveDays += (to - from).Days + 1;
        }

        int totalDaysInMonth = DateTime.DaysInMonth(year, month);
        int absentDays = Math.Max(0, workingDays - presentDays - approvedLeaveDays);
        absentDays = Math.Min(absentDays, totalDaysInMonth);

        decimal leaveDeduction = absentDays * salaryPerDay;

        var attendances = await _db.Attendances
            .Where(a => a.EmployeeId == employeeId && a.Date >= start && a.Date <= end && a.CheckInTime != null && a.CheckOutTime != null)
            .ToListAsync();

        double overtimeMinutes = 0;
        foreach (var a in attendances)
        {
            if (a.CheckInTime == null || a.CheckOutTime == null) continue;
            var totalMinutes = (a.CheckOutTime.Value - a.CheckInTime.Value).TotalMinutes;
            var standardMinutes = StandardWorkingHoursPerDay * 60;
            if (totalMinutes > standardMinutes)
                overtimeMinutes += totalMinutes - standardMinutes;
        }
        decimal overtimeHours = (decimal)(overtimeMinutes / 60);
        decimal overtimePayment = overtimeHours * structure.HourlyRate;

        decimal finalSalary = monthlySalary - leaveDeduction + overtimePayment;
        if (finalSalary < 0) finalSalary = 0;

        return new SalaryCalculationResult
        {
            BasicSalary = monthlySalary,
            WorkingDays = workingDays,
            PresentDays = presentDays,
            AbsentDays = absentDays,
            SalaryPerDay = salaryPerDay,
            LeaveDeduction = leaveDeduction,
            OvertimeHours = overtimeHours,
            OvertimePayment = overtimePayment,
            FinalSalary = finalSalary
        };
    }

    public async Task GeneratePayrollForMonthAsync(int year, int month)
    {
        var employees = await _db.Employees.Where(e => e.IsActive).ToListAsync();
        foreach (var emp in employees)
        {
            var result = await CalculateForEmployeeAsync(emp.Id, year, month);
            if (result.WorkingDays == 0) continue;

            var existing = await _db.SalarySlips.FirstOrDefaultAsync(s => s.EmployeeId == emp.Id && s.Year == year && s.Month == month);
            if (existing != null)
            {
                existing.BasicSalary = result.BasicSalary;
                existing.WorkingDays = result.WorkingDays;
                existing.PresentDays = result.PresentDays;
                existing.AbsentDays = result.AbsentDays;
                existing.SalaryPerDay = result.SalaryPerDay;
                existing.LeaveDeduction = result.LeaveDeduction;
                existing.OvertimeHours = result.OvertimeHours;
                existing.OvertimePayment = result.OvertimePayment;
                existing.FinalSalary = result.FinalSalary;
                existing.GeneratedAt = DateTime.UtcNow;
            }
            else
            {
                _db.SalarySlips.Add(new SalarySlip
                {
                    EmployeeId = emp.Id,
                    Year = year,
                    Month = month,
                    BasicSalary = result.BasicSalary,
                    WorkingDays = result.WorkingDays,
                    PresentDays = result.PresentDays,
                    AbsentDays = result.AbsentDays,
                    SalaryPerDay = result.SalaryPerDay,
                    LeaveDeduction = result.LeaveDeduction,
                    OvertimeHours = result.OvertimeHours,
                    OvertimePayment = result.OvertimePayment,
                    FinalSalary = result.FinalSalary
                });
            }
        }
        await _db.SaveChangesAsync();
    }
}
