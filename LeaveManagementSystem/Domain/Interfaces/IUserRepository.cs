namespace LeaveManagementSystem.Domain.Interfaces;

using LeaveManagementSystem.Domain.Entities;

public interface IUserRepository
{
    Task<User?> GetUserByEmailAsync(string email);
    Task<User?> GetUserByIdAsync(int id);
    Task<IEnumerable<User>> GetEmployeesByManagerIdAsync(int managerId);
}