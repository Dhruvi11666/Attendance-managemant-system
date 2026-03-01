namespace AttendanceSystem.Services;

public interface IAttendanceService
{
    Task<bool> CheckInAsync(int employeeId, string method = "Manual");
    Task<bool> CheckOutAsync(int employeeId, string method = "Manual");
    Task<bool> HasCheckedInTodayAsync(int employeeId);
    Task<bool> HasCheckedOutTodayAsync(int employeeId);
}
