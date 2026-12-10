namespace EmployeeManagement.Core.Entities
{
    public class Department
    {
        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;

        public string? Description { get; set; }

        // One department has many employees
        public ICollection<Employee> Employees { get; set; }
            = new List<Employee>();
    }
}