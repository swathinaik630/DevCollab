using DevCollab.Application.DTOs;
using DevCollab.Application.Interfaces;
using DevCollab.Domain.Entities;
using System.Security.Cryptography;
using System.Text;

namespace DevCollab.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }


    public async Task<string> RegisterAsync(RegisterRequestDto request)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email);

        if (existingUser != null)
            return "Email already registered.";

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            PasswordHash = HashPassword(request.Password),
            Role = "Member",
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);

        return "User registered successfully.";
    }

    public async Task<string> LoginAsync(LoginRequestDto request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);

        if (user == null)
            return "Invalid credentials.";

        var hashedInput = HashPassword(request.Password);

        if (user.PasswordHash != hashedInput)
            return "Invalid credentials.";

        return _tokenService.GenerateToken(user);
    }


    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    public async Task<string> UpdateUserRoleAsync(Guid userId, string role)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            return "User not found.";

        user.Role = role;

        await _userRepository.UpdateAsync(user);

        return "User role updated successfully.";
    }

}
