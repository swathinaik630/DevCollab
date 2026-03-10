using DevCollab.API.Models;
using DevCollab.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevCollab.API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IAuthService _authService;

    public UsersController(IAuthService authService)
    {
        _authService = authService;
    }

    public class UpdateRoleRequest
    {
        public string Role { get; set; } = string.Empty;
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/role")]
    public async Task<IActionResult> UpdateUserRole(Guid id, UpdateRoleRequest request)
    {
        var result = await _authService.UpdateUserRoleAsync(id, request.Role);

        if (result == "User not found.")
            return NotFound(new ApiResponse<string>(false, result));

        return Ok(new ApiResponse<string>(true, result));
    }
}
