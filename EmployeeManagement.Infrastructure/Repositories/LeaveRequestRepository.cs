
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using EmployeeManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Repositories;

public class LeaveRequestRepository : ILeaveRequestRepository
{
    private readonly AppDbContext _context;

    public LeaveRequestRepository(AppDbContext context)
    {
        _context = context;
    }

    // Get all leave requests
    public async Task<List<LeaveRequest>> GetAllAsync()
    {
        return await _context.LeaveRequests
            .Include(l => l.Employee)
            .AsNoTracking()
            .OrderByDescending(l => l.AppliedOn)
            .ToListAsync();
    }

    // Get leave request by ID
    public async Task<LeaveRequest?> GetByIdAsync(int id)
    {
        return await _context.LeaveRequests
            .Include(l => l.Employee)
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.LeaveRequestId == id);
    }

    // Get leave requests by employee
    public async Task<List<LeaveRequest>> GetByEmployeeIdAsync(int employeeId)
    {
        return await _context.LeaveRequests
            .Include(l => l.Employee)
            .AsNoTracking()
            .Where(l => l.EmployeeId == employeeId)
            .OrderByDescending(l => l.AppliedOn)
            .ToListAsync();
    }

    // Add leave request
    public async Task AddAsync(LeaveRequest leaveRequest)
    {
        await _context.LeaveRequests.AddAsync(leaveRequest);
        await _context.SaveChangesAsync();
    }

    // Update leave request
    public async Task<bool> UpdateAsync(LeaveRequest leaveRequest)
    {
        var existingRequest = await _context.LeaveRequests
            .FirstOrDefaultAsync(l =>
                l.LeaveRequestId == leaveRequest.LeaveRequestId);

        if (existingRequest == null)
        {
            return false;
        }

        existingRequest.StartDate = leaveRequest.StartDate;
        existingRequest.EndDate = leaveRequest.EndDate;
        existingRequest.Reason = leaveRequest.Reason;
        existingRequest.Status = leaveRequest.Status;

        await _context.SaveChangesAsync();

        return true;
    }

    // Check overlapping leave requests
    public async Task<bool> HasOverlappingRequestAsync(
        int employeeId,
        DateTime startDate,
        DateTime endDate,
        int? excludeLeaveRequestId = null)
    {
        return await _context.LeaveRequests.AnyAsync(l =>
            l.EmployeeId == employeeId &&
            l.Status != "Rejected" &&
            (!excludeLeaveRequestId.HasValue ||
             l.LeaveRequestId != excludeLeaveRequestId.Value) &&
            l.StartDate.Date <= endDate.Date &&
            l.EndDate.Date >= startDate.Date);
    }
    public async Task<List<LeaveRequest>> GetByStatusAsync(string status)
    {
        return await _context.LeaveRequests
            .Include(l => l.Employee)
            .AsNoTracking()
            .Where(l => l.Status.ToLower() == status.ToLower())
            .OrderByDescending(l => l.AppliedOn)
            .ToListAsync();
    }
}
