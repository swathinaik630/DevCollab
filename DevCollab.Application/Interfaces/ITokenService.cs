using DevCollab.Domain.Entities;

namespace DevCollab.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
