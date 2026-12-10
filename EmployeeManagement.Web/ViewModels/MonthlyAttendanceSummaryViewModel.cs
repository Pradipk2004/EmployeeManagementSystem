namespace EmployeeManagement.Web.ViewModels;

public class MonthlyAttendanceSummaryViewModel
{
    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    public int Month { get; set; }

    public int Year { get; set; }

    public int TotalPresentDays { get; set; }

    public int TotalAbsentDays { get; set; }

    public int TotalRecords { get; set; }

    public double TotalWorkingHours { get; set; }

    public double AverageWorkingHours { get; set; }
}