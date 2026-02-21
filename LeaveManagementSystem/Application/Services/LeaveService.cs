namespace LeaveManagementSystem.Application.Services;

using LeaveManagementSystem.Application.DTOs;
using LeaveManagementSystem.Application.Interfaces;
using LeaveManagementSystem.Domain.Entities;
using LeaveManagementSystem.Domain.Interfaces;

public class LeaveService : ILeaveService
{
    private readonly ILeaveRepository _leaveRepository;
    private readonly IUserRepository _userRepository;

    public LeaveService(ILeaveRepository leaveRepository, IUserRepository userRepository)
    {
        _leaveRepository = leaveRepository;
        _userRepository = userRepository;
    }

    public async Task<LeaveResponseDto?> ApplyLeaveAsync(int employeeId, LeaveRequestDto request)
    {
        if (request.StartDate >= request.EndDate)
            return null;

        // Check for overlapping leaves
        var hasOverlap = await _leaveRepository.CheckOverlappingLeavesAsync(
                   employeeId, request.StartDate, request.EndDate);

        if (hasOverlap)
            return null;

        var leave = new Leave
        {
            EmployeeId = employeeId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            LeaveType = Enum.Parse<LeaveType>(request.LeaveType),
            Reason = request.Reason,
            Status = LeaveStatus.Pending
        };

        var createdLeave = await _leaveRepository.CreateLeaveAsync(leave);
        return MapToDto(createdLeave);
    }

    public async Task<IEnumerable<LeaveResponseDto>> GetMyLeavesAsync(int employeeId)
    {
        var leaves = await _leaveRepository.GetLeavesByEmployeeIdAsync(employeeId);
        return leaves.Select(MapToDto);
    }

    public async Task<IEnumerable<LeaveResponseDto>> GetTeamLeavesAsync(int managerId)
    {
        var leaves = await _leaveRepository.GetLeavesByManagerAsync(managerId);
        var dtos = new List<LeaveResponseDto>();

        foreach (var leave in leaves)
        {
            dtos.Add(await MapToDtoWithEmployeeNameAsync(leave));
        }

        return dtos;
    }

    public async Task<IEnumerable<LeaveResponseDto>> GetAllLeavesAsync()
    {
        var leaves = await _leaveRepository.GetAllLeavesAsync();
        var dtos = new List<LeaveResponseDto>();

        foreach (var leave in leaves)
        {
            dtos.Add(await MapToDtoWithEmployeeNameAsync(leave));
        }

        return dtos;
    }

    public async Task<LeaveResponseDto?> ApproveLeaveAsync(int leaveId, int approverId)
    {
        var leave = await _leaveRepository.GetLeaveByIdAsync(leaveId);
        if (leave == null || leave.Status != LeaveStatus.Pending)
            return null;

        leave.Status = LeaveStatus.Approved;
        leave.ApprovedBy = approverId;
        leave.ApprovedDate = DateTime.UtcNow;

        var updatedLeave = await _leaveRepository.UpdateLeaveAsync(leave);
        return await MapToDtoWithEmployeeNameAsync(updatedLeave);
    }

    public async Task<LeaveResponseDto?> RejectLeaveAsync(int leaveId, int approverId)
    {
        var leave = await _leaveRepository.GetLeaveByIdAsync(leaveId);
        if (leave == null || leave.Status != LeaveStatus.Pending)
            return null;

        leave.Status = LeaveStatus.Rejected;
        leave.ApprovedBy = approverId;
        leave.ApprovedDate = DateTime.UtcNow;

        var updatedLeave = await _leaveRepository.UpdateLeaveAsync(leave);
        return await MapToDtoWithEmployeeNameAsync(updatedLeave);
    }

    private LeaveResponseDto MapToDto(Leave leave)
    {
        return new LeaveResponseDto
        {
            Id = leave.Id,
            EmployeeId = leave.EmployeeId,
            StartDate = leave.StartDate,
            EndDate = leave.EndDate,
            LeaveType = leave.LeaveType.ToString(),
            Reason = leave.Reason,
            Status = leave.Status.ToString(),
            AppliedDate = leave.AppliedDate,
            ApprovedBy = leave.ApprovedBy,
            ApprovedDate = leave.ApprovedDate
        };
    }

    private async Task<LeaveResponseDto> MapToDtoWithEmployeeNameAsync(Leave leave)
    {
        var employee = await _userRepository.GetUserByIdAsync(leave.EmployeeId);
        var approver = leave.ApprovedBy.HasValue
       ? await _userRepository.GetUserByIdAsync(leave.ApprovedBy.Value)
        : null;

        return new LeaveResponseDto
        {
            Id = leave.Id,
            EmployeeId = leave.EmployeeId,
            EmployeeName = employee?.FullName ?? "Unknown",
            StartDate = leave.StartDate,
            EndDate = leave.EndDate,
            LeaveType = leave.LeaveType.ToString(),
            Reason = leave.Reason,
            Status = leave.Status.ToString(),
            AppliedDate = leave.AppliedDate,
            ApprovedBy = leave.ApprovedBy,
            ApprovedByName = approver?.FullName,
            ApprovedDate = leave.ApprovedDate
        };
    }
}
