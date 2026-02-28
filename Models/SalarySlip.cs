using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceSystem.Models;

public class SalarySlip
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    [ForeignKey(nameof(EmployeeId))]
    public Employee? Employee { get; set; }

    public int Year { get; set; }
    public int Month { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal BasicSalary { get; set; }

    public int WorkingDays { get; set; }
    public int PresentDays { get; set; }
    public int AbsentDays { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SalaryPerDay { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal LeaveDeduction { get; set; }

    public decimal OvertimeHours { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal OvertimePayment { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal FinalSalary { get; set; }

    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}
