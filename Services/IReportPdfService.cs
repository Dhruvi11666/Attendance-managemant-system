namespace AttendanceSystem.Services;

public interface IReportPdfService
{
    Task<byte[]> GenerateMonthlyAttendancePdfAsync(int year, int month);
    Task<byte[]> GenerateMonthlySalaryPdfAsync(int year, int month);
}
