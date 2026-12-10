
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Infrastructure.Data;
using EmployeeManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Tests.Repositories;

public class LeaveRequestRepositoryTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    // Create a valid employee with a department.
    private static async Task<Employee> SeedEmployeeAsync(
        AppDbContext context,
        int employeeId)
    {
        var department = new Department
        {
            DepartmentName = $"Department {employeeId}",
            Description = "Test department"
        };

        context.Departments.Add(department);
        await context.SaveChangesAsync();

        var employee = new Employee
        {
            FirstName = "Test",
            LastName = $"Employee{employeeId}",
            Email = $"employee{employeeId}@test.com",
            Phone = "1234567890",
            Salary = 30000,
            JoiningDate = new DateTime(2026, 1, 1),
            DepartmentId = department.DepartmentId
        };

        context.Employees.Add(employee);
        await context.SaveChangesAsync();

        return employee;
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllLeaveRequests()
    {
        using var context = CreateContext();

        var employee1 = await SeedEmployeeAsync(context, 1);
        var employee2 = await SeedEmployeeAsync(context, 2);

        context.LeaveRequests.AddRange(
            new LeaveRequest
            {
                EmployeeId = employee1.EmployeeId,
                StartDate = new DateTime(2026, 12, 10),
                EndDate = new DateTime(2026, 12, 12),
                Reason = "Family function",
                Status = "Pending",
                AppliedOn = DateTime.Now
            },
            new LeaveRequest
            {
                EmployeeId = employee2.EmployeeId,
                StartDate = new DateTime(2026, 12, 15),
                EndDate = new DateTime(2026, 12, 16),
                Reason = "Personal work",
                Status = "Approved",
                AppliedOn = DateTime.Now
            });

        await context.SaveChangesAsync();

        var repository = new LeaveRequestRepository(context);

        var result = await repository.GetAllAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsLeaveRequest_WhenExists()
    {
        using var context = CreateContext();

        var employee = await SeedEmployeeAsync(context, 1);

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = employee.EmployeeId,
            StartDate = new DateTime(2026, 12, 10),
            EndDate = new DateTime(2026, 12, 12),
            Reason = "Family function",
            Status = "Pending",
            AppliedOn = DateTime.Now
        };

        context.LeaveRequests.Add(leaveRequest);
        await context.SaveChangesAsync();

        var repository = new LeaveRequestRepository(context);

        var result = await repository.GetByIdAsync(
            leaveRequest.LeaveRequestId);

        Assert.NotNull(result);
        Assert.Equal("Family function", result.Reason);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotExists()
    {
        using var context = CreateContext();

        var repository = new LeaveRequestRepository(context);

        var result = await repository.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByEmployeeIdAsync_ReturnsEmployeeRequests()
    {
        using var context = CreateContext();

        var employee1 = await SeedEmployeeAsync(context, 1);
        var employee2 = await SeedEmployeeAsync(context, 2);

        context.LeaveRequests.AddRange(
            new LeaveRequest
            {
                EmployeeId = employee1.EmployeeId,
                StartDate = new DateTime(2026, 12, 10),
                EndDate = new DateTime(2026, 12, 11),
                Reason = "Personal work",
                Status = "Pending",
                AppliedOn = DateTime.Now
            },
            new LeaveRequest
            {
                EmployeeId = employee2.EmployeeId,
                StartDate = new DateTime(2026, 12, 15),
                EndDate = new DateTime(2026, 12, 16),
                Reason = "Family function",
                Status = "Approved",
                AppliedOn = DateTime.Now
            });

        await context.SaveChangesAsync();

        var repository = new LeaveRequestRepository(context);

        var result = await repository.GetByEmployeeIdAsync(
            employee1.EmployeeId);

        Assert.Single(result);
        Assert.All(result, item =>
            Assert.Equal(employee1.EmployeeId, item.EmployeeId));
    }

    [Fact]
    public async Task AddAsync_AddsLeaveRequest()
    {
        using var context = CreateContext();

        var employee = await SeedEmployeeAsync(context, 1);

        var repository = new LeaveRequestRepository(context);

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = employee.EmployeeId,
            StartDate = new DateTime(2026, 12, 10),
            EndDate = new DateTime(2026, 12, 12),
            Reason = "Family function",
            Status = "Pending",
            AppliedOn = DateTime.Now
        };

        await repository.AddAsync(leaveRequest);

        var result = await context.LeaveRequests.ToListAsync();

        Assert.Single(result);
        Assert.Equal("Pending", result[0].Status);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesLeaveRequest_WhenExists()
    {
        using var context = CreateContext();

        var employee = await SeedEmployeeAsync(context, 1);

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = employee.EmployeeId,
            StartDate = new DateTime(2026, 12, 10),
            EndDate = new DateTime(2026, 12, 12),
            Reason = "Family function",
            Status = "Pending",
            AppliedOn = DateTime.Now
        };

        context.LeaveRequests.Add(leaveRequest);
        await context.SaveChangesAsync();

        var repository = new LeaveRequestRepository(context);

        leaveRequest.Status = "Approved";
        leaveRequest.Reason = "Updated reason";

        var result = await repository.UpdateAsync(leaveRequest);

        var updated = await context.LeaveRequests
            .FindAsync(leaveRequest.LeaveRequestId);

        Assert.True(result);
        Assert.NotNull(updated);
        Assert.Equal("Approved", updated.Status);
        Assert.Equal("Updated reason", updated.Reason);
    }

    [Fact]
    public async Task HasOverlappingRequestAsync_ReturnsTrue_WhenOverlapExists()
    {
        using var context = CreateContext();

        var employee = await SeedEmployeeAsync(context, 1);

        context.LeaveRequests.Add(new LeaveRequest
        {
            EmployeeId = employee.EmployeeId,
            StartDate = new DateTime(2026, 12, 10),
            EndDate = new DateTime(2026, 12, 12),
            Reason = "Family function",
            Status = "Pending",
            AppliedOn = DateTime.Now
        });

        await context.SaveChangesAsync();

        var repository = new LeaveRequestRepository(context);

        var result = await repository.HasOverlappingRequestAsync(
            employee.EmployeeId,
            new DateTime(2026, 12, 11),
            new DateTime(2026, 12, 14));

        Assert.True(result);
    }

    [Fact]
    public async Task HasOverlappingRequestAsync_ReturnsFalse_WhenExistingRequestRejected()
    {
        using var context = CreateContext();

        var employee = await SeedEmployeeAsync(context, 1);

        context.LeaveRequests.Add(new LeaveRequest
        {
            EmployeeId = employee.EmployeeId,
            StartDate = new DateTime(2026, 12, 10),
            EndDate = new DateTime(2026, 12, 12),
            Reason = "Family function",
            Status = "Rejected",
            AppliedOn = DateTime.Now
        });

        await context.SaveChangesAsync();

        var repository = new LeaveRequestRepository(context);

        var result = await repository.HasOverlappingRequestAsync(
            employee.EmployeeId,
            new DateTime(2026, 12, 11),
            new DateTime(2026, 12, 14));

        Assert.False(result);
    }

    [Fact]
    public async Task HasOverlappingRequestAsync_ExcludesCurrentRequest()
    {
        using var context = CreateContext();

        var employee = await SeedEmployeeAsync(context, 1);

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = employee.EmployeeId,
            StartDate = new DateTime(2026, 12, 10),
            EndDate = new DateTime(2026, 12, 12),
            Reason = "Family function",
            Status = "Pending",
            AppliedOn = DateTime.Now
        };

        context.LeaveRequests.Add(leaveRequest);
        await context.SaveChangesAsync();

        var repository = new LeaveRequestRepository(context);

        var result = await repository.HasOverlappingRequestAsync(
            employee.EmployeeId,
            new DateTime(2026, 12, 10),
            new DateTime(2026, 12, 12),
            leaveRequest.LeaveRequestId);

        Assert.False(result);
    }
}
