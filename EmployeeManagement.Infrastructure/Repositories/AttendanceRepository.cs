
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using EmployeeManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly AppDbContext _context;

    public AttendanceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Attendance>> GetAllAsync()
    {
        return await _context.Attendances
            .Include(a => a.Employee)
            .AsNoTracking()
            .OrderByDescending(a => a.AttendanceDate)
            .ToListAsync();
    }

    public async Task<Attendance?> GetByIdAsync(int id)
    {
        return await _context.Attendances
            .Include(a => a.Employee)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AttendanceId == id);
    }

    public async Task<List<Attendance>> GetByEmployeeIdAsync(int employeeId)
    {
        return await _context.Attendances
            .Include(a => a.Employee)
            .AsNoTracking()
            .Where(a => a.EmployeeId == employeeId)
            .OrderByDescending(a => a.AttendanceDate)
            .ToListAsync();
    }

    public async Task<Attendance?> GetTodayAttendanceAsync(int employeeId)
    {
        var today = DateTime.Today;

        return await _context.Attendances
            .FirstOrDefaultAsync(a =>
                a.EmployeeId == employeeId &&
                a.AttendanceDate.Date == today);
    }

    public async Task AddAsync(Attendance attendance)
    {
        await _context.Attendances.AddAsync(attendance);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Attendance attendance)
    {
        var existing = await _context.Attendances
            .FirstOrDefaultAsync(a =>
                a.AttendanceId == attendance.AttendanceId);

        if (existing == null)
        {
            return false;
        }

        existing.CheckIn = attendance.CheckIn;
        existing.CheckOut = attendance.CheckOut;
        existing.Status = attendance.Status;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<Attendance>> GetByDateRangeAsync(
        DateTime startDate,
        DateTime endDate)
    {
        var endExclusive = endDate.Date.AddDays(1);

        return await _context.Attendances
            .Include(a => a.Employee)
            .AsNoTracking()
            .Where(a =>
                a.AttendanceDate >= startDate.Date &&
                a.AttendanceDate < endExclusive)
            .OrderByDescending(a => a.AttendanceDate)
            .ToListAsync();
    }

    public async Task<List<Attendance>> GetEmployeeAttendanceByDateRangeAsync(
        int employeeId,
        DateTime startDate,
        DateTime endDate)
    {
        var endExclusive = endDate.Date.AddDays(1);

        return await _context.Attendances
            .Include(a => a.Employee)
            .AsNoTracking()
            .Where(a =>
                a.EmployeeId == employeeId &&
                a.AttendanceDate >= startDate.Date &&
                a.AttendanceDate < endExclusive)
            .OrderByDescending(a => a.AttendanceDate)
            .ToListAsync();
    }

}
