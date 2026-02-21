namespace LeaveManagementSystem.Infrastructure.Data;

using LeaveManagementSystem.Domain.Entities;
using LeaveManagementSystem.Domain.Interfaces;

public class UserRepository : IUserRepository
{
    private static readonly List<User> Users = new()
    {
        new User 
        { 
            Id = 1, 
            Email = "admin@tvs.com", 
            Password = BCrypt.Net.BCrypt.HashPassword("admin123"), 
            FullName = "Admin User", 
            Role = UserRole.Admin, 
            CreatedAt = DateTime.UtcNow 
        },
        new User 
        { 
            Id = 2, 
            Email = "manager@tvs.com", 
            Password = BCrypt.Net.BCrypt.HashPassword("manager123"), 
            FullName = "Manager User", 
            Role = UserRole.Manager, 
            CreatedAt = DateTime.UtcNow 
        },
        new User 
        { 
            Id = 3, 
            Email = "prashant@tvs.com", 
            Password = BCrypt.Net.BCrypt.HashPassword("employee123"), 
            FullName = "Prashant Praveen", 
            Role = UserRole.Employee, 
            ManagerId = 2,
            CreatedAt = DateTime.UtcNow 
        },
        new User 
        { 
            Id = 4, 
            Email = "avinash@tvs.com", 
            Password = BCrypt.Net.BCrypt.HashPassword("employee123"), 
            FullName = "Avinash", 
            Role = UserRole.Employee, 
            ManagerId = 2,
            CreatedAt = DateTime.UtcNow 
        }
    };

    public Task<User?> GetUserByEmailAsync(string email)
    {
        var user = Users.FirstOrDefault(u => u.Email == email);
        return Task.FromResult(user);
    }

    public Task<User?> GetUserByIdAsync(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        return Task.FromResult(user);
    }

    public Task<IEnumerable<User>> GetEmployeesByManagerIdAsync(int managerId)
    {
        var employees = Users.Where(u => u.ManagerId == managerId && u.Role == UserRole.Employee);
        return Task.FromResult(employees);
    }
}