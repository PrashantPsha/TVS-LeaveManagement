namespace LeaveManagementSystem.Infrastructure.Data;

using LeaveManagementSystem.Domain.Entities;
using LeaveManagementSystem.Domain.Interfaces;

public class LeaveRepository : ILeaveRepository
{
    private static readonly List<Leave> Leaves = new();
    private static int _leaveIdCounter = 1;
    private readonly IUserRepository _userRepository;

    public LeaveRepository(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<Leave?> GetLeaveByIdAsync(int id)
    {
        var leave = Leaves.FirstOrDefault(l => l.Id == id);
        return Task.FromResult(leave);
    }

    public Task<IEnumerable<Leave>> GetLeavesByEmployeeIdAsync(int employeeId)
    {
        var leaves = Leaves.Where(l => l.EmployeeId == employeeId).ToList();
        return Task.FromResult(leaves.AsEnumerable());
    }

    public async Task<IEnumerable<Leave>> GetLeavesByManagerAsync(int managerId)
    {
        var employees = await _userRepository.GetEmployeesByManagerIdAsync(managerId);
        var employeeIds = employees.Select(e => e.Id).ToList();
        var managerLeaves = Leaves.Where(l => employeeIds.Contains(l.EmployeeId)).ToList();
        return managerLeaves.AsEnumerable();
    }

    public Task<IEnumerable<Leave>> GetAllLeavesAsync()
    {
        return Task.FromResult(Leaves.AsEnumerable());
    }

    public Task<Leave> CreateLeaveAsync(Leave leave)
    {
        leave.Id = _leaveIdCounter++;
        leave.AppliedDate = DateTime.UtcNow;
        leave.Status = LeaveStatus.Pending;
        Leaves.Add(leave);
        return Task.FromResult(leave);
    }

    public Task<Leave> UpdateLeaveAsync(Leave leave)
    {
        var existingLeave = Leaves.FirstOrDefault(l => l.Id == leave.Id);
        if (existingLeave != null)
        {
            existingLeave.Status = leave.Status;
            existingLeave.ApprovedBy = leave.ApprovedBy;
            existingLeave.ApprovedDate = leave.ApprovedDate;
        }
        return Task.FromResult(leave);
    }

    public Task<bool> CheckOverlappingLeavesAsync(int employeeId, DateTime startDate, DateTime endDate, int? excludeLeaveId = null)
    {
        var overlappingLeaves = Leaves.Where(l =>
            l.EmployeeId == employeeId &&
            l.Status == LeaveStatus.Approved &&
            l.Id != excludeLeaveId &&
            l.StartDate <= endDate &&
            l.EndDate >= startDate
        ).Any();

        return Task.FromResult(overlappingLeaves);
    }
}