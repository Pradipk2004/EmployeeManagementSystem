
using EmployeeManagement.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class RoleManagementController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public RoleManagementController(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpPost("assign")]
    public async Task<IActionResult> AssignRole(
        [FromBody] AssignRoleDto request)
    {
        // Find user by email.
        var user = await _userManager.FindByEmailAsync(
            request.Email
        );

        if (user == null)
        {
            return NotFound(new
            {
                message = "User not found."
            });
        }

        // Validate role.
        var roleExists = await _roleManager.RoleExistsAsync(
            request.Role
        );

        if (!roleExists)
        {
            return BadRequest(new
            {
                message = "Invalid role."
            });
        }

        // Check whether user already has this role.
        var alreadyAssigned = await _userManager.IsInRoleAsync(
            user,
            request.Role
        );

        if (alreadyAssigned)
        {
            return Conflict(new
            {
                message = "User already has this role."
            });
        }

        // Assign role to user.
        var result = await _userManager.AddToRoleAsync(
            user,
            request.Role
        );

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                errors = result.Errors.Select(e => e.Description)
            });
        }

        return Ok(new
        {
            message = "Role assigned successfully.",
            email = user.Email,
            role = request.Role
        });
    }
}
