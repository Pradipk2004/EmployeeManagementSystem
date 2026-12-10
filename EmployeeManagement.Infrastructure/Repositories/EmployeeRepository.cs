using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using EmployeeManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        // Constructor Injection
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get all employees
        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees
                .Include(e => e.Department)
                .AsNoTracking()
                .ToListAsync();
        }

        // Get employee by ID
        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmployeeId == id);
        }

        // Add employee
        public async Task AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);

            await _context.SaveChangesAsync();
        }

        // Update employee
        public async Task<bool> UpdateAsync(Employee employee)
        {
            var existingEmployee = await _context.Employees
                .FindAsync(employee.EmployeeId);

            if (existingEmployee == null)
            {
                return false;
            }

            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.Email = employee.Email;
            existingEmployee.Phone = employee.Phone;
            existingEmployee.Salary = employee.Salary;
            existingEmployee.JoiningDate = employee.JoiningDate;
            existingEmployee.DepartmentId = employee.DepartmentId;

            await _context.SaveChangesAsync();

            return true;
        }

        // Delete employee
        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return false;
            }

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> EmailExistsAsync(
        string email,
        int? excludeEmployeeId = null)
        {
            return await _context.Employees.AnyAsync(e =>
                e.Email.ToLower() == email.ToLower() &&
                (excludeEmployeeId == null ||
                 e.EmployeeId != excludeEmployeeId));
        }
        public async Task<bool> DepartmentExistsAsync(int departmentId)
        {
            return await _context.Departments
                .AnyAsync(d => d.DepartmentId == departmentId);
        }
        public async Task<List<Employee>> SearchAsync(string searchTerm)
        {
            var query = _context.Employees
                .Include(e => e.Department)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(e =>
                    e.FirstName.Contains(searchTerm) ||
                    e.LastName.Contains(searchTerm) ||
                    e.Email.Contains(searchTerm));
            }

            return await query.ToListAsync();
        }
        public async Task<List<Employee>> GetByDepartmentAsync(int departmentId)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .AsNoTracking()
                .Where(e => e.DepartmentId == departmentId)
                .ToListAsync();
        }
        public async Task<(List<Employee> Employees, int TotalCount)> GetPagedAsync(
    int pageNumber,
    int pageSize,
    string? searchTerm,
    int? departmentId)
        {
            var query = _context.Employees
                .Include(e => e.Department)
                .AsNoTracking()
                .AsQueryable();

            // Search by employee name or email.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(e =>
                    e.FirstName.Contains(searchTerm) ||
                    e.LastName.Contains(searchTerm) ||
                    e.Email.Contains(searchTerm));
            }

            // Filter by department.
            if (departmentId.HasValue && departmentId.Value > 0)
            {
                query = query.Where(e =>
                    e.DepartmentId == departmentId.Value);
            }

            // Count records before pagination.
            var totalCount = await query.CountAsync();

            // Retrieve only the requested page.
            var employees = await query
                .OrderBy(e => e.EmployeeId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (employees, totalCount);
        }
    }
}