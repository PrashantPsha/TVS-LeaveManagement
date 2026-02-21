namespace LeaveManagementSystem.Application.Interfaces;

using LeaveManagementSystem.Application.DTOs;

public interface ILeaveService
{
    Task<LeaveResponseDto?> ApplyLeaveAsync(int employeeId, LeaveRequestDto request);
    Task<IEnumerable<LeaveResponseDto>> GetMyLeavesAsync(int employeeId);
    Task<IEnumerable<LeaveResponseDto>> GetTeamLeavesAsync(int managerId);
    Task<IEnumerable<LeaveResponseDto>> GetAllLeavesAsync();
    Task<LeaveResponseDto?> ApproveLeaveAsync(int leaveId, int approverId);
    Task<LeaveResponseDto?> RejectLeaveAsync(int leaveId, int approverId);
}
