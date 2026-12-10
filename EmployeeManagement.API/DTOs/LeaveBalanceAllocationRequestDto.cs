
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.DTOs;

public class LeaveBalanceAllocationRequestDto
{
    [Range(1, int.MaxValue)]
    public int EmployeeId { get; set; }

    [Range(2000, 2100)]
    public int Year { get; set; }

    [Range(0, 365)]
    public int TotalAllocated { get; set; }
}
