using DevCollab.Application.DTOs;
using DevCollab.Application.Interfaces;
using DevCollab.Domain.Entities;

namespace DevCollab.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<Project> CreateProjectAsync(CreateProjectDto request, Guid ownerId)
    {
        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            OwnerId = ownerId,
            CreatedAt = DateTime.UtcNow
        };

        await _projectRepository.AddAsync(project);

        return project;
    }

    public async Task<Project?> GetProjectByIdAsync(Guid projectId, Guid currentUserId, string role)
    {
        var project = await _projectRepository.GetByIdAsync(projectId);

        if (project == null)
            return null;

        // Admin can access any project
        if (role == "Admin")
            return project;

        // Owner can access their own project
        if (project.OwnerId == currentUserId)
            return project;

        // Otherwise, pretend it does not exist
        return null;
    }

    public async Task<List<Project>> GetMyProjectsAsync(Guid ownerId)
    {
        return await _projectRepository.GetByOwnerIdAsync(ownerId);
    }

    public async Task<Project?> UpdateProjectAsync(
    Guid projectId,
    UpdateProjectDto request,
    Guid currentUserId,
    string role)
    {
        var project = await _projectRepository.GetByIdAsync(projectId);

        if (project == null)
            return null;

        // Only Owner can update
        if (project.OwnerId != currentUserId)
            return null;

        project.Name = request.Name;
        project.Description = request.Description;

        await _projectRepository.UpdateAsync(project);

        return project;
    }


    public async Task<bool> DeleteProjectAsync(
    Guid projectId,
    Guid currentUserId,
    string role)
    {
        var project = await _projectRepository.GetByIdAsync(projectId);

        if (project == null)
            return false;

        // Owner can delete
        if (project.OwnerId == currentUserId)
        {
            await _projectRepository.DeleteAsync(project);
            return true;
        }

        // Admin can force delete
        if (role == "Admin")
        {
            await _projectRepository.DeleteAsync(project);
            return true;
        }

        return false;
    }
}
