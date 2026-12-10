
namespace EmployeeManagement.Web.ViewModels;

public class AttendanceViewModel
{
    public int AttendanceId { get; set; }

    public int EmployeeId { get; set; }

    public string? EmployeeName { get; set; }

    public DateTime AttendanceDate { get; set; }

    public DateTime? CheckIn { get; set; }

    public DateTime? CheckOut { get; set; }

    public string Status { get; set; } = string.Empty;

    public double? WorkingHours { get; set; }
}
