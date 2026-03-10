using DevCollab.API.Models;
using DevCollab.Application.DTOs;
using DevCollab.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevCollab.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto request)
    {
        var result = await _authService.RegisterAsync(request);

        if (result == "Email already registered.")
            return BadRequest(new ApiResponse<string>(false, result));

        return Ok(new ApiResponse<string>(true, result));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);

        if (result == "Invalid credentials.")
            return Unauthorized(new ApiResponse<string>(false, result));

        return Ok(new ApiResponse<string>(true, "Login successful", result));
    }

    [Authorize]
    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        return Ok(new ApiResponse<string>(true, "Authorized user"));
    }
}
