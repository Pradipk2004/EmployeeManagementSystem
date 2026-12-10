
using EmployeeManagement.API.DTOs;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EmployeeManagement.API.Services;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceRepository _attendanceRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly CurrentEmployeeService _currentEmployeeService;

    public AttendanceController(
        IAttendanceRepository attendanceRepository,
        IEmployeeRepository employeeRepository,
        CurrentEmployeeService currentEmployeeService)
    {
        _attendanceRepository = attendanceRepository;
        _employeeRepository = employeeRepository;
        _currentEmployeeService = currentEmployeeService;
    }

    // GET: api/attendance
    [Authorize(Roles = "Admin,HR")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var records = await _attendanceRepository.GetAllAsync();

        var response = records.Select(MapToResponse).ToList();

        return Ok(response);
    }

    // GET: api/attendance/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var attendance = await _attendanceRepository.GetByIdAsync(id);

        if (attendance == null)
        {
            return NotFound(new { message = "Attendance record not found." });
        }
        if (!IsAdminOrHr())
        {
            var currentEmployeeId = await GetCurrentEmployeeIdAsync();

            if (currentEmployeeId == null ||
                attendance.EmployeeId != currentEmployeeId.Value)
            {
                return Forbid();
            }
        }

        return Ok(MapToResponse(attendance));
    }

    // GET: api/attendance/employee/5
    [HttpGet("employee/{employeeId:int}")]
    public async Task<IActionResult> GetByEmployeeId(int employeeId)
    {
        var employeeExists =
            await _employeeRepository.GetByIdAsync(employeeId);

        if (employeeExists == null)
        {
            return NotFound(new { message = "Employee not found." });
        }
        if (!IsAdminOrHr())
        {
            var currentEmployeeId = await GetCurrentEmployeeIdAsync();

            if (currentEmployeeId == null ||
                employeeId != currentEmployeeId.Value)
            {
                return Forbid();
            }
        }

        var records =
            await _attendanceRepository.GetByEmployeeIdAsync(employeeId);

        return Ok(records.Select(MapToResponse).ToList());
    }

    private static AttendanceResponseDto MapToResponse(
        Attendance attendance)
    {
        double? workingHours = null;

        if (attendance.CheckIn.HasValue &&
            attendance.CheckOut.HasValue)
        {
            workingHours = (
                attendance.CheckOut.Value - attendance.CheckIn.Value
            ).TotalHours;
        }

        return new AttendanceResponseDto
        {
            AttendanceId = attendance.AttendanceId,
            EmployeeId = attendance.EmployeeId,
            EmployeeName = attendance.Employee == null
                ? null
                : $"{attendance.Employee.FirstName} {attendance.Employee.LastName}",
            AttendanceDate = attendance.AttendanceDate,
            CheckIn = attendance.CheckIn,
            CheckOut = attendance.CheckOut,
            Status = attendance.Status,
            WorkingHours = workingHours
        };
    }

    // POST: api/attendance/checkin
    [Authorize(Roles = "Admin,HR")]
    [HttpPost("checkin")]
    public async Task<IActionResult> CheckIn(
        [FromBody] AttendanceRequestDto request)
    {
        int employeeId = request.EmployeeId;

        if (!IsAdminOrHr())
        {
            var currentEmployeeId = await GetCurrentEmployeeIdAsync();

            if (currentEmployeeId == null)
            {
                return Forbid();
            }

            // Always use the employee ID from the authenticated account.
            employeeId = currentEmployeeId.Value;
        }
        // 1. Verify employee exists
        var employee = await _employeeRepository.GetByIdAsync(
            request.EmployeeId);

        if (employee == null)
        {
            return NotFound(new
            {
                message = "Employee not found."
            });
        }

        // 2. Check today's attendance
        var existingAttendance =
            await _attendanceRepository.GetTodayAttendanceAsync(
                request.EmployeeId);

        if (existingAttendance != null)
        {
            return Conflict(new
            {
                message = "Employee has already checked in today."
            });
        }

        // 3. Create attendance record
        var attendance = new Attendance
        {
            EmployeeId = request.EmployeeId,
            AttendanceDate = DateTime.Today,
            CheckIn = DateTime.Now,
            CheckOut = null,
            Status = "Present"
        };

        // 4. Save to database
        await _attendanceRepository.AddAsync(attendance);

        // 5. Return response
        var response = new AttendanceResponseDto
        {
            AttendanceId = attendance.AttendanceId,
            EmployeeId = attendance.EmployeeId,
            EmployeeName = $"{employee.FirstName} {employee.LastName}",
            AttendanceDate = attendance.AttendanceDate,
            CheckIn = attendance.CheckIn,
            CheckOut = null,
            Status = attendance.Status,
            WorkingHours = null
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = attendance.AttendanceId },
            response);
    }

    // PUT: api/attendance/checkout/1
    [Authorize(Roles = "Admin,HR")]
    [HttpPut("checkout/{employeeId:int}")]
    public async Task<IActionResult> CheckOut(int employeeId)
    {
        if (!IsAdminOrHr())
        {
            var currentEmployeeId = await GetCurrentEmployeeIdAsync();

            if (currentEmployeeId == null)
            {
                return Forbid();
            }

            employeeId = currentEmployeeId.Value;
        }
        // 1. Verify employee exists
        var employee = await _employeeRepository.GetByIdAsync(employeeId);

        if (employee == null)
        {
            return NotFound(new
            {
                message = "Employee not found."
            });
        }

        // 2. Get today's attendance
        var attendance =
            await _attendanceRepository.GetTodayAttendanceAsync(employeeId);

        if (attendance == null)
        {
            return NotFound(new
            {
                message = "Employee has not checked in today."
            });
        }

        // 3. Prevent duplicate checkout
        if (attendance.CheckOut.HasValue)
        {
            return Conflict(new
            {
                message = "Employee has already checked out today."
            });
        }

        // 4. Record checkout time
        attendance.CheckOut = DateTime.Now;

        // 5. Update database
        var updated = await _attendanceRepository.UpdateAsync(attendance);

        if (!updated)
        {
            return NotFound(new
            {
                message = "Attendance record not found."
            });
        }

        // 6. Calculate working hours
        var workingHours =
            (attendance.CheckOut.Value - attendance.CheckIn!.Value).TotalHours;

        // 7. Return response
        var response = new AttendanceResponseDto
        {
            AttendanceId = attendance.AttendanceId,
            EmployeeId = attendance.EmployeeId,
            EmployeeName = $"{employee.FirstName} {employee.LastName}",
            AttendanceDate = attendance.AttendanceDate,
            CheckIn = attendance.CheckIn,
            CheckOut = attendance.CheckOut,
            Status = attendance.Status,
            WorkingHours = Math.Round(workingHours, 2)
        };

        return Ok(response);
    }

    // GET: api/attendance/date-range?startDate=2026-12-01&endDate=2026-12-31
    [Authorize(Roles = "Admin,HR")]
    [HttpGet("date-range")]
    public async Task<IActionResult> GetByDateRange(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        if (startDate.Date > endDate.Date)
        {
            return BadRequest(new
            {
                message = "Start date cannot be after end date."
            });
        }

        var records = await _attendanceRepository
            .GetByDateRangeAsync(startDate, endDate);

        return Ok(records.Select(MapToResponse).ToList());
    }

    // GET: api/attendance/employee/1/date-range
    [HttpGet("employee/{employeeId:int}/date-range")]
    public async Task<IActionResult> GetEmployeeAttendanceByDateRange(
        int employeeId,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        if (startDate.Date > endDate.Date)
        {
            return BadRequest(new
            {
                message = "Start date cannot be after end date."
            });
        }

        var employee = await _employeeRepository.GetByIdAsync(employeeId);

        if (employee == null)
        {
            return NotFound(new
            {
                message = "Employee not found."
            });
        }
        if (!IsAdminOrHr())
        {
            var currentEmployeeId = await GetCurrentEmployeeIdAsync();

            if (currentEmployeeId == null ||
                employeeId != currentEmployeeId.Value)
            {
                return Forbid();
            }
        }

        var records = await _attendanceRepository
            .GetEmployeeAttendanceByDateRangeAsync(
                employeeId, startDate, endDate);

        return Ok(records.Select(MapToResponse).ToList());
    }

    // GET: api/attendance/employee/1/monthly-summary?month=12&year=2026
    [HttpGet("employee/{employeeId:int}/monthly-summary")]
    public async Task<IActionResult> GetMonthlySummary(
        int employeeId,
        [FromQuery] int month,
        [FromQuery] int year)
    {
        // 1. Validate month and year
        if (month < 1 || month > 12 || year < 2000 || year > 2100)
        {
            return BadRequest(new
            {
                message = "Invalid month or year."
            });
        }

        // 2. Verify employee
        var employee =
            await _employeeRepository.GetByIdAsync(employeeId);

        if (employee == null)
        {
            return NotFound(new
            {
                message = "Employee not found."
            });
        }
        if (!IsAdminOrHr())
        {
            var currentEmployeeId = await GetCurrentEmployeeIdAsync();

            if (currentEmployeeId == null ||
                employeeId != currentEmployeeId.Value)
            {
                return Forbid();
            }
        }

        // 3. Calculate date range
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1);

        // 4. Retrieve attendance records
        var records = await _attendanceRepository.GetByDateRangeAsync(
            startDate,
            endDate.AddDays(-1));

        var employeeRecords = records
            .Where(a => a.EmployeeId == employeeId)
            .ToList();

        // 5. Calculate summary
        var totalPresentDays = employeeRecords
            .Count(a => a.Status == "Present");

        var totalAbsentDays = employeeRecords
            .Count(a => a.Status == "Absent");

        var totalWorkingHours = employeeRecords
            .Where(a => a.CheckIn.HasValue && a.CheckOut.HasValue)
            .Sum(a => (
                a.CheckOut!.Value - a.CheckIn!.Value
            ).TotalHours);

        var completedRecords = employeeRecords
            .Where(a => a.CheckIn.HasValue && a.CheckOut.HasValue)
            .ToList();

        var averageWorkingHours = completedRecords.Count > 0
            ? totalWorkingHours / completedRecords.Count
            : 0;

        // 6. Create response
        var response = new MonthlyAttendanceSummaryDto
        {
            EmployeeId = employee.EmployeeId,
            EmployeeName = $"{employee.FirstName} {employee.LastName}",
            Month = month,
            Year = year,
            TotalPresentDays = totalPresentDays,
            TotalAbsentDays = totalAbsentDays,
            TotalRecords = employeeRecords.Count,
            TotalWorkingHours = Math.Round(totalWorkingHours, 2),
            AverageWorkingHours = Math.Round(averageWorkingHours, 2)
        };

        return Ok(response);
    }
    private bool IsAdminOrHr()
    {
        return User.IsInRole("Admin") ||
               User.IsInRole("HR");
    }

    private async Task<int?> GetCurrentEmployeeIdAsync()
    {
        return await _currentEmployeeService.GetEmployeeIdAsync(User);
    }





}
