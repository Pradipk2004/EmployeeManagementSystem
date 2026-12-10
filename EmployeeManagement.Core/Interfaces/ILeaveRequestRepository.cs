
using EmployeeManagement.Core.Entities;

namespace EmployeeManagement.Core.Interfaces;

public interface ILeaveRequestRepository
{
    // Get all leave requests
    Task<List<LeaveRequest>> GetAllAsync();

    // Get a leave request by ID
    Task<LeaveRequest?> GetByIdAsync(int id);

    // Get leave requests for a particular employee
    Task<List<LeaveRequest>> GetByEmployeeIdAsync(int employeeId);

    // Add a new leave request
    Task AddAsync(LeaveRequest leaveRequest);

    // Update an existing leave request
    Task<bool> UpdateAsync(LeaveRequest leaveRequest);

    // Check whether an employee has overlapping leave
    Task<bool> HasOverlappingRequestAsync(
        int employeeId,
        DateTime startDate,
        DateTime endDate,
        int? excludeLeaveRequestId = null);
    Task<List<LeaveRequest>> GetByStatusAsync(string status);
}
