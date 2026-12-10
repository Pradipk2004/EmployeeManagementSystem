
namespace EmployeeManagement.Core.Entities;

public class LeaveBalance
{
    public int LeaveBalanceId { get; set; }

    public int EmployeeId { get; set; }

    public int Year { get; set; }

    public int TotalAllocated { get; set; }

    public int UsedDays { get; set; }

    public int RemainingDays { get; set; }

    public Employee? Employee { get; set; }
}
