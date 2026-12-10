
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using EmployeeManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Repositories;

public class LeaveBalanceRepository : ILeaveBalanceRepository
{
    private readonly AppDbContext _context;

    public LeaveBalanceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<LeaveBalance?> GetByIdAsync(int id)
    {
        return await _context.LeaveBalances
            .Include(lb => lb.Employee)
            .FirstOrDefaultAsync(lb => lb.LeaveBalanceId == id);
    }

    public async Task<LeaveBalance?> GetByEmployeeAndYearAsync(
        int employeeId,
        int year)
    {
        return await _context.LeaveBalances
            .FirstOrDefaultAsync(lb =>
                lb.EmployeeId == employeeId &&
                lb.Year == year);
    }

    public async Task<IEnumerable<LeaveBalance>> GetByEmployeeIdAsync(
        int employeeId)
    {
        return await _context.LeaveBalances
            .Where(lb => lb.EmployeeId == employeeId)
            .OrderByDescending(lb => lb.Year)
            .ToListAsync();
    }

    public async Task<IEnumerable<LeaveBalance>> GetByYearAsync(
        int year)
    {
        return await _context.LeaveBalances
            .Include(lb => lb.Employee)
            .Where(lb => lb.Year == year)
            .OrderBy(lb => lb.EmployeeId)
            .ToListAsync();
    }

    public async Task AddAsync(LeaveBalance leaveBalance)
    {
        await _context.LeaveBalances.AddAsync(leaveBalance);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(LeaveBalance leaveBalance)
    {
        _context.LeaveBalances.Update(leaveBalance);
        await _context.SaveChangesAsync();
    }
}
