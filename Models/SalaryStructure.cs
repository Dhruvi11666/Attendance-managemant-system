using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceSystem.Models;

public class SalaryStructure
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    [ForeignKey(nameof(EmployeeId))]
    public Employee? Employee { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal MonthlySalary { get; set; }

    /// <summary>Working days per month (e.g. 22).</summary>
    public int WorkingDaysPerMonth { get; set; } = 22;

    /// <summary>Hourly rate for overtime calculation.</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal HourlyRate { get; set; }

    public DateTime EffectiveFrom { get; set; } = DateTime.Today;
    public DateTime? EffectiveTo { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
