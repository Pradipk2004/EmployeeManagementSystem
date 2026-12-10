
using EmployeeManagement.Core.Entities;

namespace EmployeeManagement.Core.Interfaces;

public interface ILeaveBalanceRepository
{
    Task<LeaveBalance?> GetByIdAsync(int id);

    Task<LeaveBalance?> GetByEmployeeAndYearAsync(
        int employeeId,
        int year);

    Task<IEnumerable<LeaveBalance>> GetByEmployeeIdAsync(
        int employeeId);

    Task<IEnumerable<LeaveBalance>> GetByYearAsync(
        int year);

    Task AddAsync(LeaveBalance leaveBalance);

    Task UpdateAsync(LeaveBalance leaveBalance);
}
