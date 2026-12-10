
using System.Security.Claims;
using EmployeeManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Services;

public class CurrentEmployeeService
{
    private readonly AppDbContext _context;

    public CurrentEmployeeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int?> GetEmployeeIdAsync(
        ClaimsPrincipal user)
    {
        // Get Identity user ID from the JWT.
        var identityUserId = user.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(identityUserId))
        {
            return null;
        }

        // Find the linked Employee record.
        var employeeId = await _context.Employees
            .Where(e => e.IdentityUserId == identityUserId)
            .Select(e => (int?)e.EmployeeId)
            .SingleOrDefaultAsync();

        return employeeId;
    }
}
