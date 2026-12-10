namespace EmployeeManagement.Core.Entities
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Link to ASP.NET Core Identity user
        public string? IdentityUserId { get; set; }

        public string? Phone { get; set; }

        public decimal Salary { get; set; }

        public DateTime JoiningDate { get; set; }

        // Foreign Key
        public int DepartmentId { get; set; }

        // Navigation Property
        public Department? Department { get; set; }
    }
}