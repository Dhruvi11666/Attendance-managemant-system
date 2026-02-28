using System.ComponentModel.DataAnnotations;

namespace AttendanceSystem.Models;

public class SystemSettings
{
    [Key]
    [StringLength(100)]
    public string Key { get; set; } = string.Empty;

    [StringLength(500)]
    public string Value { get; set; } = string.Empty;
}
