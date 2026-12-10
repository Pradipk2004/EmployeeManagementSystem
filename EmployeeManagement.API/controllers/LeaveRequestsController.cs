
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
public class LeaveRequestsController : ControllerBase
{
    private readonly ILeaveRequestRepository _leaveRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly CurrentEmployeeService _currentEmployeeService;
    private readonly LeaveBalanceService _leaveBalanceService;
    private readonly ILeaveBalanceRepository _leaveBalanceRepository;

    public LeaveRequestsController(
    ILeaveRequestRepository leaveRepository,
    IEmployeeRepository employeeRepository,
    CurrentEmployeeService currentEmployeeService,
    LeaveBalanceService leaveBalanceService,
    ILeaveBalanceRepository leaveBalanceRepository)
    {
        _leaveRepository = leaveRepository;
        _employeeRepository = employeeRepository;
        _currentEmployeeService = currentEmployeeService;
        _leaveBalanceService = leaveBalanceService;
        _leaveBalanceRepository = leaveBalanceRepository;
    }

    // GET: api/leaverequests
    [Authorize(Roles = "Admin,HR")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var requests = await _leaveRepository.GetAllAsync();

        var response = requests.Select(MapToResponse).ToList();

        return Ok(response);
    }

    // GET: api/leaverequests/5
    [Authorize(Roles = "Admin,HR,Employee")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var request = await _leaveRepository.GetByIdAsync(id);

        if (request == null)
        {
            return NotFound(new
            {
                message = "Leave request not found."
            });
        }
        if (!IsAdminOrHr())
        {
            var currentEmployeeId = await GetCurrentEmployeeIdAsync();

            if (currentEmployeeId == null ||
                request.EmployeeId != currentEmployeeId.Value)
            {
                return Forbid();
            }
        }

        return Ok(MapToResponse(request));
    }

    // GET: api/leaverequests/employee/5
    [Authorize(Roles = "Admin,HR,Employee")]
    [HttpGet("employee/{employeeId:int}")]
    public async Task<IActionResult> GetByEmployeeId(int employeeId)
    {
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

        var requests =
            await _leaveRepository.GetByEmployeeIdAsync(employeeId);

        var response = requests.Select(MapToResponse).ToList();

        return Ok(response);
    }

    // POST: api/leaverequests
    [Authorize(Roles = "Admin,HR,Employee")]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] LeaveRequestCreateDto request)
    {
        int employeeId = request.EmployeeId;

        if (!IsAdminOrHr())
        {
            var currentEmployeeId = await GetCurrentEmployeeIdAsync();

            if (currentEmployeeId == null)
            {
                return Forbid();
            }

            employeeId = currentEmployeeId.Value;
        }
        // Validate dates
        if (request.StartDate == default ||
            request.EndDate == default)
        {
            return BadRequest(new
            {
                message = "Start date and end date are required."
            });
        }

        if (request.EndDate.Date < request.StartDate.Date)
        {
            return BadRequest(new
            {
                message = "End date cannot be earlier than start date."
            });
        }

        // Verify employee
        var employee =
            await _employeeRepository.GetByIdAsync(request.EmployeeId);

        if (employee == null)
        {
            return NotFound(new
            {
                message = "Employee not found."
            });
        }

        // Check overlapping leave
        var hasOverlap =
            await _leaveRepository.HasOverlappingRequestAsync(
                request.EmployeeId,
                request.StartDate,
                request.EndDate);

        if (hasOverlap)
        {
            return Conflict(new
            {
                message = "An overlapping leave request already exists."
            });
        }

        // Create leave request
        // Create leave request
        var leaveRequest = new LeaveRequest
        {
            EmployeeId = request.EmployeeId,

            // Do NOT assign Employee = employee here.
            // We only want to insert the LeaveRequest.

            StartDate = request.StartDate.Date,
            EndDate = request.EndDate.Date,
            Reason = request.Reason,
            Status = "Pending",
            AppliedOn = DateTime.Now
        };

        await _leaveRepository.AddAsync(leaveRequest);

        // Prepare response
        var response = new LeaveRequestResponseDto
        {
            LeaveRequestId = leaveRequest.LeaveRequestId,
            EmployeeId = leaveRequest.EmployeeId,
            EmployeeName = $"{employee.FirstName} {employee.LastName}",
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Reason = leaveRequest.Reason,
            Status = leaveRequest.Status,
            AppliedOn = leaveRequest.AppliedOn,
            TotalDays = (leaveRequest.EndDate - leaveRequest.StartDate).Days + 1
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = leaveRequest.LeaveRequestId },
            response
        );
    }
    // GET: api/leaverequests/status/Pending
    [Authorize(Roles = "Admin,HR")]
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(string status)
    {
        var allowedStatuses = new[]
        {
        "Pending",
        "Approved",
        "Rejected"
    };

        var validStatus = allowedStatuses.FirstOrDefault(
            s => s.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (validStatus == null)
        {
            return BadRequest(new
            {
                message = "Invalid status. Use Pending, Approved, or Rejected."
            });
        }

        var requests =
            await _leaveRepository.GetByStatusAsync(validStatus);

        var response = requests.Select(MapToResponse).ToList();

        return Ok(response);
    }

    // Map Entity to Response DTO
    private static LeaveRequestResponseDto MapToResponse(
        LeaveRequest request)
    {
        return new LeaveRequestResponseDto
        {
            LeaveRequestId = request.LeaveRequestId,
            EmployeeId = request.EmployeeId,
            EmployeeName = request.Employee == null
                ? string.Empty
                : $"{request.Employee.FirstName} {request.Employee.LastName}",
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Reason = request.Reason,
            Status = request.Status,
            AppliedOn = request.AppliedOn,
            TotalDays =
                (request.EndDate.Date - request.StartDate.Date).Days + 1
        };
    }
    // PUT: api/leaverequests/approve/5

    // PUT: api/leaverequests/approve/5
    [Authorize(Roles = "Admin,HR")]
    [HttpPut("approve/{id:int}")]
    public async Task<IActionResult> Approve(int id)
    {
        var leaveRequest =
            await _leaveRepository.GetByIdAsync(id);

        if (leaveRequest == null)
        {
            return NotFound(new
            {
                message = "Leave request not found."
            });
        }

        if (leaveRequest.Status != "Pending")
        {
            return BadRequest(new
            {
                message = "Only pending leave requests can be approved."
            });
        }

        // STEP 1: Validate leave balance for every affected year.
        for (int year = leaveRequest.StartDate.Year;
             year <= leaveRequest.EndDate.Year;
             year++)
        {
            var balance = await _leaveBalanceRepository
                .GetByEmployeeAndYearAsync(
                leaveRequest.EmployeeId,
                year);

            if (balance == null)
            {
                return BadRequest(new
                {
                    message = $"Leave balance is not allocated for {year}."
                });
            }

            // Calculate the portion of leave falling in this year.
            var yearStart = new DateTime(year, 1, 1);
            var yearEnd = new DateTime(year, 12, 31);

            var effectiveStart =
                leaveRequest.StartDate.Date < yearStart
                    ? yearStart
                    : leaveRequest.StartDate.Date;

            var effectiveEnd =
                leaveRequest.EndDate.Date > yearEnd
                    ? yearEnd
                    : leaveRequest.EndDate.Date;

            int requestedDays =
                (effectiveEnd - effectiveStart).Days + 1;

            int alreadyUsedDays =
                await _leaveBalanceService.CalculateUsedDaysAsync(
                    leaveRequest.EmployeeId,
                    year);

            int totalRequiredDays =
                alreadyUsedDays + requestedDays;

            if (totalRequiredDays > balance.TotalAllocated)
            {
                return BadRequest(new
                {
                    message = $"Insufficient leave balance for {year}.",
                    allocatedDays = balance.TotalAllocated,
                    usedDays = alreadyUsedDays,
                    requestedDays = requestedDays,
                    remainingDays =
                        balance.TotalAllocated - alreadyUsedDays
                });
            }
        }

        // STEP 2: Approve the leave request.
        leaveRequest.Status = "Approved";

        var updated =
            await _leaveRepository.UpdateAsync(leaveRequest);

        if (!updated)
        {
            return NotFound(new
            {
                message = "Unable to update leave request."
            });
        }

        // STEP 3: Refresh the balance after successful approval.
        for (int year = leaveRequest.StartDate.Year;
             year <= leaveRequest.EndDate.Year;
             year++)
        {
            await _leaveBalanceService.RefreshBalanceAsync(
                leaveRequest.EmployeeId,
                year);
        }

        return Ok(new
        {
            message = "Leave request approved successfully.",
            leaveRequestId = id,
            status = leaveRequest.Status
        });
    }

    // PUT: api/leaverequests/reject/5
    [Authorize(Roles = "Admin,HR")]
    [HttpPut("reject/{id:int}")]
    public async Task<IActionResult> Reject(int id)
    {
        var leaveRequest =
            await _leaveRepository.GetByIdAsync(id);

        if (leaveRequest == null)
        {
            return NotFound(new
            {
                message = "Leave request not found."
            });
        }

        if (leaveRequest.Status != "Pending")
        {
            return BadRequest(new
            {
                message = "Only pending leave requests can be rejected."
            });
        }

        leaveRequest.Status = "Rejected";

        var updated =
            await _leaveRepository.UpdateAsync(leaveRequest);

        if (!updated)
        {
            return NotFound(new
            {
                message = "Unable to update leave request."
            });
        }

        return Ok(new
        {
            message = "Leave request rejected successfully.",
            leaveRequestId = id,
            status = leaveRequest.Status
        });
    }
    private bool IsAdminOrHr()
    {
        return User.IsInRole("Admin") ||
               User.IsInRole("HR");
    }
    // GET: api/leaverequests/mine
    [Authorize(Roles = "Employee")]
    [HttpGet("mine")]
    public async Task<IActionResult> GetMyLeaveRequests()
    {
        var employeeId = await GetCurrentEmployeeIdAsync();

        if (employeeId == null)
        {
            return Forbid();
        }

        var requests = await _leaveRepository
            .GetByEmployeeIdAsync(employeeId.Value);

        var response = requests
            .Select(MapToResponse)
            .ToList();

        return Ok(response);
    }

    private async Task<int?> GetCurrentEmployeeIdAsync()
    {
        return await _currentEmployeeService.GetEmployeeIdAsync(User);
    }
}
