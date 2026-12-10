
namespace EmployeeManagement.Web.ViewModels;

public class LeaveRequestViewModel
{
    public int LeaveRequestId { get; set; }

    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string Reason { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime AppliedOn { get; set; }

    public int TotalDays { get; set; }
}
