namespace EmployeeManagement.Web.ViewModels;

public class AttendanceActionViewModel
{
    public int EmployeeId { get; set; }

    public List<DepartmentViewModel> Departments { get; set; } = new();
}