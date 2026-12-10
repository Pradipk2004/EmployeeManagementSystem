using EmployeeManagement.Core.Entities;
using EmployeeManagement.Infrastructure.Data;
using EmployeeManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EmployeeManagement.Tests.Repositories;

public class EmployeeRepositoryTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllEmployees()
    {
        // Arrange
        using var context = CreateContext();

        context.Departments.Add(new Department
        {
            DepartmentId = 1,
            DepartmentName = "IT"
        });

        context.Employees.Add(new Employee
        {
            FirstName = "Rahul",
            LastName = "Patil",
            Email = "rahul@gmail.com",
            Salary = 35000,
            JoiningDate = DateTime.Now,
            DepartmentId = 1
        });

        await context.SaveChangesAsync();

        var repository = new EmployeeRepository(context);

        // Act
        var employees = await repository.GetAllAsync();

        // Assert
        Assert.Single(employees);
        Assert.Equal("Rahul", employees[0].FirstName);
        Assert.Equal("IT", employees[0].Department.DepartmentName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsEmployee_WhenEmployeeExists()
    {
        // Arrange
        using var context = CreateContext();

        context.Departments.Add(new Department
        {
            DepartmentId = 1,
            DepartmentName = "IT"
        });

        var employee = new Employee
        {
            FirstName = "Amit",
            LastName = "Sharma",
            Email = "amit@gmail.com",
            Salary = 40000,
            JoiningDate = DateTime.Now,
            DepartmentId = 1
        };

        context.Employees.Add(employee);
        await context.SaveChangesAsync();

        var repository = new EmployeeRepository(context);

        // Act
        var result = await repository.GetByIdAsync(employee.EmployeeId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Amit", result.FirstName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenEmployeeDoesNotExist()
    {
        // Arrange
        using var context = CreateContext();

        var repository = new EmployeeRepository(context);

        // Act
        var result = await repository.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_RemovesEmployee_WhenEmployeeExists()
    {
        // Arrange
        using var context = CreateContext();

        context.Departments.Add(new Department
        {
            DepartmentId = 1,
            DepartmentName = "IT"
        });

        var employee = new Employee
        {
            FirstName = "Ravi",
            LastName = "Kumar",
            Email = "ravi@gmail.com",
            Salary = 30000,
            JoiningDate = DateTime.Now,
            DepartmentId = 1
        };

        context.Employees.Add(employee);
        await context.SaveChangesAsync();

        var repository = new EmployeeRepository(context);

        // Act
        var result = await repository.DeleteAsync(employee.EmployeeId);

        // Assert
        Assert.True(result);
        Assert.Null(await context.Employees.FindAsync(employee.EmployeeId));
    }
}