using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Web.ViewModels;

public class EmployeeViewModel
{
    public int EmployeeId { get; set; }
    public List<DepartmentViewModel> Departments { get; set; } = new();

    [Required]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    [Range(0.01, 10000000)]
    public decimal Salary { get; set; }

    [DataType(DataType.Date)]
    public DateTime JoiningDate { get; set; }

    public int DepartmentId { get; set; }

    public string? DepartmentName { get; set; }
}