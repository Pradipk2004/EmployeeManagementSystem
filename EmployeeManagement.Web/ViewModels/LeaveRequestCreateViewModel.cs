
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Web.ViewModels;

public class LeaveRequestCreateViewModel
{
    [Required(ErrorMessage = "Please select an employee.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid employee.")]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Start date is required.")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End date is required.")]
    public DateTime EndDate { get; set; }

    [Required(ErrorMessage = "Reason is required.")]
    [StringLength(500, MinimumLength = 5,
        ErrorMessage = "Reason must be between 5 and 500 characters.")]
    public string Reason { get; set; } = string.Empty;

    public List<EmployeeViewModel> Employees { get; set; } = new();
}
