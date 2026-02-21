namespace LeaveManagementSystem.Application.Interfaces;

using LeaveManagementSystem.Application.DTOs;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
}
