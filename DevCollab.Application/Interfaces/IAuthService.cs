using DevCollab.Application.DTOs;

namespace DevCollab.Application.Interfaces;

public interface IAuthService
{
    Task<string> RegisterAsync(RegisterRequestDto request);

    Task<string> LoginAsync(LoginRequestDto request);

    Task<string> UpdateUserRoleAsync(Guid userId, string role);

}
