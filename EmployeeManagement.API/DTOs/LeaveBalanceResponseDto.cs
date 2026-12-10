
namespace EmployeeManagement.API.DTOs;

public class LeaveBalanceResponseDto
{
    public int LeaveBalanceId { get; set; }

    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    public int Year { get; set; }

    public int TotalAllocated { get; set; }

    public int UsedDays { get; set; }

    public int RemainingDays { get; set; }
}
