using DevCollab.Application.DTOs;
using DevCollab.Domain.Entities;

namespace DevCollab.Application.Interfaces;

public interface IProjectService
{
    Task<Project> CreateProjectAsync(CreateProjectDto request, Guid ownerId);

    Task<Project?> GetProjectByIdAsync(Guid projectId, Guid currentUserId, string role);
    Task<List<Project>> GetMyProjectsAsync(Guid ownerId);

    Task<Project?> UpdateProjectAsync(Guid projectId, UpdateProjectDto request, Guid currentUserId, string role);

    Task<bool> DeleteProjectAsync(Guid projectId, Guid currentUserId, string role);
}
