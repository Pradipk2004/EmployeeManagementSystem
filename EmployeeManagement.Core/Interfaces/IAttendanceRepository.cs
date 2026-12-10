
using EmployeeManagement.Core.Entities;

namespace EmployeeManagement.Core.Interfaces;

public interface IAttendanceRepository
{
    Task<List<Attendance>> GetAllAsync();

    Task<Attendance?> GetByIdAsync(int id);

    Task<List<Attendance>> GetByEmployeeIdAsync(int employeeId);

    Task<Attendance?> GetTodayAttendanceAsync(int employeeId);

    Task AddAsync(Attendance attendance);

    Task<bool> UpdateAsync(Attendance attendance);
    Task<List<Attendance>> GetByDateRangeAsync(
    DateTime startDate,
    DateTime endDate);

    Task<List<Attendance>> GetEmployeeAttendanceByDateRangeAsync(
        int employeeId,
        DateTime startDate,
        DateTime endDate);
}
