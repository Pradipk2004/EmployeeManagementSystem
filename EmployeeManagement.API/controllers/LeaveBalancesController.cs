using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Services;
using EmployeeManagement.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeaveBalancesController : ControllerBase
{
    private readonly ILeaveBalanceRepository _repository;
    private readonly LeaveBalanceService _leaveBalanceService;
    private readonly CurrentEmployeeService _currentEmployeeService;

    public LeaveBalancesController(
        ILeaveBalanceRepository repository,
        LeaveBalanceService leaveBalanceService,
        CurrentEmployeeService currentEmployeeService)
    {
        _repository = repository;
        _leaveBalanceService = leaveBalanceService;
        _currentEmployeeService = currentEmployeeService;
    }

    private bool IsAdminOrHr()
    {
        return User.IsInRole("Admin") ||
               User.IsInRole("HR");
    }

    private async Task<int?> GetCurrentEmployeeIdAsync()
    {
        return await _currentEmployeeService
            .GetEmployeeIdAsync(User);
    }

    private static LeaveBalanceResponseDto MapToResponse(
        EmployeeManagement.Core.Entities.LeaveBalance balance)
    {
        return new LeaveBalanceResponseDto
        {
            LeaveBalanceId = balance.LeaveBalanceId,
            EmployeeId = balance.EmployeeId,
            EmployeeName = balance.Employee == null
                ? string.Empty
                : $"{balance.Employee.FirstName} {balance.Employee.LastName}",
            Year = balance.Year,
            TotalAllocated = balance.TotalAllocated,
            UsedDays = balance.UsedDays,
            RemainingDays = balance.RemainingDays
        };
    }

    // GET: api/leavebalances
    // Admin/HR: View all balances for the current year.
    [HttpGet]
    [Authorize(Roles = "Admin,HR")]
    public async Task<IActionResult> GetAll()
    {
        int year = DateTime.UtcNow.Year;

        var balances = await _repository.GetByYearAsync(year);

        var response = balances
            .Select(MapToResponse)
            .ToList();

        return Ok(response);
    }

    // GET: api/leavebalances/employee/12
    [HttpGet("employee/{employeeId:int}")]
    public async Task<IActionResult> GetByEmployee(
        int employeeId)
    {
        if (!IsAdminOrHr())
        {
            var currentEmployeeId =
                await GetCurrentEmployeeIdAsync();

            if (currentEmployeeId == null)
                return Forbid();

            if (currentEmployeeId.Value != employeeId)
                return Forbid();
        }

        var balances = await _repository
            .GetByEmployeeIdAsync(employeeId);

        var response = balances
            .Select(MapToResponse)
            .ToList();

        return Ok(response);
    }

    // GET: api/leavebalances/mine
    [HttpGet("mine")]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> GetMyBalances()
    {
        var employeeId = await GetCurrentEmployeeIdAsync();

        if (employeeId == null)
            return Forbid();

        var balances = await _repository
            .GetByEmployeeIdAsync(employeeId.Value);

        var response = balances
            .Select(MapToResponse)
            .ToList();

        return Ok(response);
    }

    // POST: api/leavebalances/allocate
    [HttpPost("allocate")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<IActionResult> Allocate(
        LeaveBalanceAllocationRequestDto request)
    {
        var result = await _leaveBalanceService
            .AllocateOrUpdateBalanceAsync(
                request.EmployeeId,
                request.Year,
                request.TotalAllocated);

        return Ok(MapToResponse(result));
    }
}
