using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceSystem.Models;

public class Employee
{
    public int Id { get; set; }

    [Required]
    [StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser? User { get; set; }

    [Required]
    [StringLength(200)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(100)]
    public string Department { get; set; } = string.Empty;

    [StringLength(50)]
    public string Designation { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Phone { get; set; }

    public DateTime JoinDate { get; set; } = DateTime.Today;

    /// <summary>Unique QR code value for this employee (e.g. Guid).</summary>
    [StringLength(100)]
    public string QrCode { get; set; } = string.Empty;

    /// <summary>JSON array of 128 face descriptor values for face recognition (face-api.js).</summary>
    [StringLength(8000)]
    public string? FaceDescriptorJson { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<SalaryStructure> SalaryStructures { get; set; } = new List<SalaryStructure>();
    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public virtual ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    public virtual ICollection<SalarySlip> SalarySlips { get; set; } = new List<SalarySlip>();
}
