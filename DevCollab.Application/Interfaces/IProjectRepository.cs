using DevCollab.Domain.Entities;

namespace DevCollab.Application.Interfaces;

public interface IProjectRepository
{
    Task AddAsync(Project project);

    Task<Project?> GetByIdAsync(Guid id);

    Task<List<Project>> GetByOwnerIdAsync(Guid ownerId);

    Task UpdateAsync(Project project);
    Task DeleteAsync(Project project);
}
