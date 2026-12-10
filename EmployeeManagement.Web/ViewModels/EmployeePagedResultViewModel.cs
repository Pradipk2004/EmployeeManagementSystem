
namespace EmployeeManagement.Web.ViewModels;

public class EmployeePagedResultViewModel
{
    public List<EmployeeViewModel> Employees { get; set; } = new();

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages { get; set; }
}
