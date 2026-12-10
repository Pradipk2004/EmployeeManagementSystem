using EmployeeManagement.Core.Entities;

namespace EmployeeManagement.Core.Interfaces
{
    public interface IEmployeeRepository
    {
        // Get all employees
        Task<List<Employee>> GetAllAsync();

        // Get employee by ID
        Task<Employee?> GetByIdAsync(int id);

        // Add employee
        Task AddAsync(Employee employee);

        // Update employee
        Task<bool> UpdateAsync(Employee employee);

        // Delete employee
        Task<bool> DeleteAsync(int id);
        Task<bool> EmailExistsAsync(
        string email,
        int? excludeEmployeeId = null);
        Task<bool> DepartmentExistsAsync(int departmentId);
        Task<List<Employee>> SearchAsync(string searchTerm);
        Task<List<Employee>> GetByDepartmentAsync(int departmentId);
        Task<(List<Employee> Employees, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? searchTerm,
        int? departmentId);
    }
}