
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;

namespace EmployeeManagement.API.Services;

public class LeaveBalanceService
{
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly ILeaveBalanceRepository _leaveBalanceRepository;

    public LeaveBalanceService(
        ILeaveRequestRepository leaveRequestRepository,
        ILeaveBalanceRepository leaveBalanceRepository)
    {
        _leaveRequestRepository = leaveRequestRepository;
        _leaveBalanceRepository = leaveBalanceRepository;
    }

    public async Task<int> CalculateUsedDaysAsync(
        int employeeId,
        int year)
    {
        var requests = await _leaveRequestRepository
            .GetByEmployeeIdAsync(employeeId);

        var yearStart = new DateTime(year, 1, 1);
        var yearEnd = new DateTime(year, 12, 31);

        int usedDays = 0;

        foreach (var request in requests)
        {
            if (!string.Equals(
                request.Status,
                "Approved",
                StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var startDate = request.StartDate.Date;
            var endDate = request.EndDate.Date;

            if (endDate < yearStart || startDate > yearEnd)
            {
                continue;
            }

            var effectiveStart =
                startDate < yearStart ? yearStart : startDate;

            var effectiveEnd =
                endDate > yearEnd ? yearEnd : endDate;

            usedDays += (effectiveEnd - effectiveStart).Days + 1;
        }

        return usedDays;
    }

    public async Task<LeaveBalance> AllocateOrUpdateBalanceAsync(
        int employeeId,
        int year,
        int totalAllocated)
    {
        if (totalAllocated < 0)
        {
            throw new ArgumentException(
                "Total allocated days cannot be negative.");
        }

        var usedDays = await CalculateUsedDaysAsync(
            employeeId, year);

        if (totalAllocated < usedDays)
        {
            throw new InvalidOperationException(
                $"Allocation cannot be less than already used days ({usedDays}).");
        }

        var balance = await _leaveBalanceRepository
            .GetByEmployeeAndYearAsync(employeeId, year);

        if (balance == null)
        {
            balance = new LeaveBalance
            {
                EmployeeId = employeeId,
                Year = year,
                TotalAllocated = totalAllocated,
                UsedDays = usedDays,
                RemainingDays = totalAllocated - usedDays
            };

            await _leaveBalanceRepository.AddAsync(balance);
        }
        else
        {
            balance.TotalAllocated = totalAllocated;
            balance.UsedDays = usedDays;
            balance.RemainingDays = totalAllocated - usedDays;

            await _leaveBalanceRepository.UpdateAsync(balance);
        }

        return balance;
    }
    public async Task RefreshBalanceAsync(
    int employeeId,
    int year)
    {
        var balance = await _leaveBalanceRepository
            .GetByEmployeeAndYearAsync(employeeId, year);

        if (balance == null)
        {
            return;
        }

        int usedDays = await CalculateUsedDaysAsync(
            employeeId,
            year);

        balance.UsedDays = usedDays;

        balance.RemainingDays =
            balance.TotalAllocated - usedDays;

        await _leaveBalanceRepository.UpdateAsync(balance);
    }
}
