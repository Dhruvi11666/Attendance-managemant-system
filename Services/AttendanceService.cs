using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Data;
using AttendanceSystem.Models;

namespace AttendanceSystem.Services;

public class AttendanceService : IAttendanceService
{
    private readonly ApplicationDbContext _db;

    public AttendanceService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<bool> CheckInAsync(int employeeId, string method = "Manual")
    {
        var today = DateTime.Today;
        var existing = await _db.Attendances.FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date == today);
        if (existing != null)
            return false;

        _db.Attendances.Add(new Attendance
        {
            EmployeeId = employeeId,
            Date = today,
            CheckInTime = DateTime.Now.TimeOfDay,
            CheckInMethod = method
        });
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CheckOutAsync(int employeeId, string method = "Manual")
    {
        var today = DateTime.Today;
        var record = await _db.Attendances.FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date == today);
        if (record == null || record.CheckOutTime != null)
            return false;

        record.CheckOutTime = DateTime.Now.TimeOfDay;
        record.CheckOutMethod = method ?? "Manual";
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> HasCheckedInTodayAsync(int employeeId)
    {
        var today = DateTime.Today;
        return await _db.Attendances.AnyAsync(a => a.EmployeeId == employeeId && a.Date == today && a.CheckInTime != null);
    }

    public async Task<bool> HasCheckedOutTodayAsync(int employeeId)
    {
        var today = DateTime.Today;
        return await _db.Attendances.AnyAsync(a => a.EmployeeId == employeeId && a.Date == today && a.CheckOutTime != null);
    }
}
