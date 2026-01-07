using LabTrack.Api.Models;

namespace LabTrack.Api.Services;

public interface IAuthService
{
    Task<AuthResult> LoginAsync(LoginRequest request);
    Task<AuthResult> RegisterAsync(RegisterRequest request);
}

public record AuthResult(bool Success, string Message, string? Token = null, User? User = null);
public record LoginRequest(string Username, string Password);
public record RegisterRequest(string Username, string Password, string Role);
