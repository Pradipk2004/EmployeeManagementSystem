using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.DTOs
{
    public class EmployeeRequestDto
    {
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

        [Range(0.01, 10000000,
        ErrorMessage = "Salary must be greater than zero and within the allowed limit")]
        public decimal Salary { get; set; }

        [Required]
        public DateTime? JoiningDate { get; set; }

        
        [Range(1, int.MaxValue,
        ErrorMessage = "Please select a valid Department ID")]
        public int DepartmentId { get; set; }
    }
}