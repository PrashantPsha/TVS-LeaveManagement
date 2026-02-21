using LeaveManagementSystem.Domain.Entities;

public interface ILeaveRepository
{
    Task<Leave?> GetLeaveByIdAsync(int id);
    Task<IEnumerable<Leave>> GetLeavesByEmployeeIdAsync(int employeeId);
    Task<IEnumerable<Leave>> GetLeavesByManagerAsync(int managerId);
    Task<IEnumerable<Leave>> GetAllLeavesAsync();
    Task<Leave> CreateLeaveAsync(Leave leave);
    Task<Leave> UpdateLeaveAsync(Leave leave);
    Task<bool> CheckOverlappingLeavesAsync(int employeeId, DateTime startDate, DateTime endDate, int? excludeLeaveId = null);
}