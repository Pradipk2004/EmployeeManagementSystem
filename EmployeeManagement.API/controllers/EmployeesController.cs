
using EmployeeManagement.API.DTOs;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using EmployeeManagement.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EmployeeManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _repository;

        public EmployeesController(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        // Convert Employee entity into Response DTO
        private static EmployeeResponseDto MapToResponse(Employee employee)
        {
            return new EmployeeResponseDto
            {
                EmployeeId = employee.EmployeeId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Phone = employee.Phone,
                Salary = employee.Salary,
                JoiningDate = employee.JoiningDate,
                DepartmentId = employee.DepartmentId
            };
        }

        // POST: api/employees
        [Authorize(Roles = "Admin,HR")]
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(EmployeeRequestDto dto)
        {
            // Check whether department exists
            var departmentExists =
                await _repository.DepartmentExistsAsync(dto.DepartmentId);

            if (!departmentExists)
            {
                return BadRequest(new
                {
                    message = "Invalid Department ID"
                });
            }

            // Check duplicate email
            var emailExists =
                await _repository.EmailExistsAsync(dto.Email);

            if (emailExists)
            {
                return Conflict(new
                {
                    message = "Email already exists"
                });
            }

            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Salary = dto.Salary,
                JoiningDate = dto.JoiningDate!.Value,
                DepartmentId = dto.DepartmentId
            };

            await _repository.AddAsync(employee);

            return CreatedAtAction(
                nameof(GetEmployeeById),
                new { id = employee.EmployeeId },
                MapToResponse(employee)
            );
        }


        // GET: api/employees
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _repository.GetAllAsync();

            var response = employees.Select(MapToResponse).ToList();

            return Ok(response);
        }
        [Authorize(Roles = "Admin,HR")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(
        int id,
        EmployeeRequestDto dto)
        {
            // Check whether employee exists
            var existingEmployee = await _repository.GetByIdAsync(id);

            if (existingEmployee == null)
            {
                return NotFound(new
                {
                    message = "Employee not found"
                });
            }

            // Check department
            var departmentExists =
                await _repository.DepartmentExistsAsync(dto.DepartmentId);

            if (!departmentExists)
            {
                return BadRequest(new
                {
                    message = "Invalid Department ID"
                });
            }

            // Check duplicate email, excluding current employee
            var emailExists =
                await _repository.EmailExistsAsync(dto.Email, id);

            if (emailExists)
            {
                return Conflict(new
                {
                    message = "Email already exists"
                });
            }

            var employee = new Employee
            {
                EmployeeId = id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Salary = dto.Salary,
                JoiningDate = dto.JoiningDate!.Value,
                DepartmentId = dto.DepartmentId
            };

            var result = await _repository.UpdateAsync(employee);

            if (!result)
            {
                return NotFound(new
                {
                    message = "Employee not found"
                });
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _repository.DeleteAsync(id);

            if (!result)
            {
                return NotFound(new
                {
                    message = "Employee not found"
                });
            }

            return NoContent();
        }


        // GET: api/employees/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
            {
                return NotFound(new
                {
                    message = "Employee not found"
                });
            }

            return Ok(MapToResponse(employee));
        }
        // GET: api/employees/search?searchTerm=John
        [HttpGet("search")]
        public async Task<IActionResult> SearchEmployees(
            [FromQuery] string searchTerm)
        {
            var employees = await _repository.SearchAsync(searchTerm);

            var response = employees
                .Select(MapToResponse)
                .ToList();

            return Ok(response);
        }
        [HttpGet("department/{departmentId:int}")]
        public async Task<IActionResult> GetEmployeesByDepartment(
        int departmentId)
        {
            var exists = await _repository
                .DepartmentExistsAsync(departmentId);

            if (!exists)
            {
                return NotFound(new
                {
                    message = "Department not found."
                });
            }

            var employees = await _repository
                .GetByDepartmentAsync(departmentId);

            var response = employees
                .Select(MapToResponse)
                .ToList();

            return Ok(response);
        }
        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedEmployees(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? searchTerm = null,
    [FromQuery] int? departmentId = null)
        {
            // Validate pagination parameters.
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new
                {
                    message = "Page number must be at least 1 and page size must be between 1 and 100."
                });
            }

            // Validate department if supplied.
            if (departmentId.HasValue && departmentId.Value > 0)
            {
                var departmentExists = await _repository
                    .DepartmentExistsAsync(departmentId.Value);

                if (!departmentExists)
                {
                    return NotFound(new
                    {
                        message = "Department not found."
                    });
                }
            }

            // Get paginated employees from repository.
            var result = await _repository.GetPagedAsync(
                pageNumber,
                pageSize,
                searchTerm,
                departmentId);

            // Convert employees to response DTOs.
            var employees = result.Employees
                .Select(MapToResponse)
                .ToList();

            // Return pagination information.
            return Ok(new
            {
                employees,
                pageNumber,
                pageSize,
                totalCount = result.TotalCount,
                totalPages = (int)Math.Ceiling(
                    result.TotalCount / (double)pageSize)
            });
        }

    }
}
