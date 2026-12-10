
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Services;
using EmployeeManagement.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly JwtTokenService _jwtTokenService;
    private readonly AppDbContext _context;

    public AuthController(
        UserManager<IdentityUser> userManager,
        JwtTokenService jwtTokenService,
        AppDbContext context)
    {
        _userManager = userManager;
        _jwtTokenService = jwtTokenService;
        _context = context;
    }

    // POST: api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequestDto request)
    {
        // Step 1: Find the existing employee.
        var employee = await _context.Employees
            .SingleOrDefaultAsync(e => e.Email == request.Email);

        if (employee == null)
        {
            return BadRequest(new
            {
                message = "No employee record found with this email. Please contact HR."
            });
        }

        // Step 2: Check whether employee is already linked.
        if (!string.IsNullOrWhiteSpace(employee.IdentityUserId))
        {
            return Conflict(new
            {
                message = "This employee already has a login account."
            });
        }

        // Step 3: Check whether Identity account already exists.
        var existingUser = await _userManager.FindByEmailAsync(
            request.Email);

        if (existingUser != null)
        {
            return Conflict(new
            {
                message = "This email is already registered."
            });
        }

        // Step 4: Begin database transaction.
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        // Step 5: Create Identity user.
        var user = new IdentityUser
        {
            UserName = request.Email,
            Email = request.Email,
            EmailConfirmed = false
        };

        var result = await _userManager.CreateAsync(
            user,
            request.Password);

        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();

            return BadRequest(new
            {
                message = "Registration failed.",
                errors = result.Errors.Select(e => e.Description)
            });
        }

        // Step 6: Assign Employee role.
        var roleResult = await _userManager.AddToRoleAsync(
            user,
            "Employee");

        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync();

            return BadRequest(new
            {
                message = "Role assignment failed.",
                errors = roleResult.Errors.Select(e => e.Description)
            });
        }

        // Step 7: Link Identity user to Employee record.
        employee.IdentityUserId = user.Id;

        await _context.SaveChangesAsync();

        // Step 8: Commit transaction.
        await transaction.CommitAsync();

        return Ok(new
        {
            message = "Employee account registered successfully.",
            userId = user.Id,
            employeeId = employee.EmployeeId,
            email = user.Email,
            role = "Employee"
        });
    }

    // POST: api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(
            request.Email);

        if (user == null)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        var isPasswordValid =
            await _userManager.CheckPasswordAsync(
                user,
                request.Password);

        if (!isPasswordValid)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        // Generate JWT token.
        var token = await _jwtTokenService.GenerateTokenAsync(user);
        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new
        {
            message = "Login successful.",
            token,
            expiration = DateTime.UtcNow.AddMinutes(60),
            userId = user.Id,
            email = user.Email,
            roles
        });
    }
}
