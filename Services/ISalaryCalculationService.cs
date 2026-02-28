namespace AttendanceSystem.Services;

public interface ISalaryCalculationService
{
    Task<SalaryCalculationResult> CalculateForEmployeeAsync(int employeeId, int year, int month);
    Task GeneratePayrollForMonthAsync(int year, int month);
}

public class SalaryCalculationResult
{
    public decimal BasicSalary { get; set; }
    public int WorkingDays { get; set; }
    public int PresentDays { get; set; }
    public int AbsentDays { get; set; }
    public decimal SalaryPerDay { get; set; }
    public decimal LeaveDeduction { get; set; }
    public decimal OvertimeHours { get; set; }
    public decimal OvertimePayment { get; set; }
    public decimal FinalSalary { get; set; }
}
