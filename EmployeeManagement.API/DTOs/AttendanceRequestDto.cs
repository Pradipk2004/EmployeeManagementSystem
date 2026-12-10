
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.DTOs;

public class AttendanceRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int EmployeeId { get; set; }

    [Required]
    public DateTime AttendanceDate { get; set; }

    public DateTime? CheckIn { get; set; }

    public DateTime? CheckOut { get; set; }

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Present";
}
