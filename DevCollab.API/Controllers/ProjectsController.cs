using DevCollab.API.Models;
using DevCollab.Application.DTOs;
using DevCollab.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DevCollab.API.Controllers;

[ApiController]
[Route("api/projects")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    // POST: api/projects
    [HttpPost]
    public async Task<IActionResult> CreateProject(CreateProjectDto request)
    {
        var userId = GetUserIdFromToken();

        var project = await _projectService.CreateProjectAsync(request, userId);

        return Ok(new ApiResponse<object>(true, "Project created successfully", new
        {
            project.Id,
            project.Name,
            project.Description,
            project.OwnerId,
            project.CreatedAt
        }));
    }

    // GET: api/projects/my
    [HttpGet("my")]
    public async Task<IActionResult> GetMyProjects()
    {
        var userId = GetUserIdFromToken();

        var projects = await _projectService.GetMyProjectsAsync(userId);

        return Ok(new ApiResponse<object>(true, "Projects fetched successfully", projects));
    }

    // GET: api/projects/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProjectById(Guid id)
    {
        var userId = GetUserIdFromToken();
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";

        var project = await _projectService.GetProjectByIdAsync(id, userId, role);

        if (project == null)
            return NotFound(new ApiResponse<string>(false, "Project not found"));

        return Ok(new ApiResponse<object>(true, "Project fetched successfully", project));
    }

    private Guid GetUserIdFromToken()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userIdClaim == null)
            throw new UnauthorizedAccessException("Invalid token");

        return Guid.Parse(userIdClaim);
    }

    // PUT: api/projects/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(Guid id, UpdateProjectDto request)
    {
        var userId = GetUserIdFromToken();
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";

        var updatedProject = await _projectService.UpdateProjectAsync(id, request, userId, role);

        if (updatedProject == null)
            return NotFound(new ApiResponse<string>(false, "Project not found or access denied"));

        return Ok(new ApiResponse<object>(true, "Project updated successfully", updatedProject));
    }

    // DELETE: api/projects/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(Guid id)
    {
        var userId = GetUserIdFromToken();
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";

        var deleted = await _projectService.DeleteProjectAsync(id, userId, role);

        if (!deleted)
            return NotFound(new ApiResponse<string>(false, "Project not found or access denied"));

        return Ok(new ApiResponse<string>(true, "Project deleted successfully"));
    }
}
