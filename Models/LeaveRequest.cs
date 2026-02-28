using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceSystem.Models;

public class LeaveRequest
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    [ForeignKey(nameof(EmployeeId))]
    public Employee? Employee { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    /// <summary>Sick, Casual, etc.</summary>
    [Required]
    [StringLength(50)]
    public string LeaveType { get; set; } = "Casual";

    [StringLength(500)]
    public string? Reason { get; set; }

    /// <summary>Pending, Approved, Rejected</summary>
    [StringLength(20)]
    public string Status { get; set; } = "Pending";

    [StringLength(450)]
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAt { get; set; }
    [StringLength(500)]
    public string? AdminRemarks { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
