namespace LeaveManagementSystem.Controllers;

using LeaveManagementSystem.Application.DTOs;
using LeaveManagementSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeaveController : ControllerBase
{
    private readonly ILeaveService _leaveService;

    public LeaveController(ILeaveService leaveService)
    {
        _leaveService = leaveService;
    }

    [HttpPost("apply")]
    [Authorize(Roles = "Employee")]
    public async Task<ActionResult<LeaveResponseDto>> ApplyLeave([FromBody] LeaveRequestDto request)
    {
        var employeeId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        if (employeeId == 0)
            return Unauthorized();

        var result = await _leaveService.ApplyLeaveAsync(employeeId, request);

        if (result == null)
            return BadRequest("Failed to apply leave. Check date range and overlapping leaves.");

        return Ok(result);
    }

    [HttpGet("my")]
    [Authorize(Roles = "Employee")]
    public async Task<ActionResult<IEnumerable<LeaveResponseDto>>> GetMyLeaves()
    {
        var employeeId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        if (employeeId == 0)
            return Unauthorized();

        var leaves = await _leaveService.GetMyLeavesAsync(employeeId);
        return Ok(leaves);
    }

    [HttpGet("team")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<IEnumerable<LeaveResponseDto>>> GetTeamLeaves()
    {
        var managerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        if (managerId == 0)
            return Unauthorized();

        var leaves = await _leaveService.GetTeamLeavesAsync(managerId);
        return Ok(leaves);
    }

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<LeaveResponseDto>> ApproveLeave(int id)
    {
        var managerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        if (managerId == 0)
            return Unauthorized();

        var result = await _leaveService.ApproveLeaveAsync(id, managerId);

        if (result == null)
            return NotFound("Leave request not found or already processed");

        return Ok(result);
    }

    [HttpPut("{id}/reject")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<LeaveResponseDto>> RejectLeave(int id)
    {
        var managerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        if (managerId == 0)
            return Unauthorized();

        var result = await _leaveService.RejectLeaveAsync(id, managerId);

        if (result == null)
            return NotFound("Leave request not found or already processed");

        return Ok(result);
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<LeaveResponseDto>>> GetAllLeaves()
    {
        var leaves = await _leaveService.GetAllLeavesAsync();
        return Ok(leaves);
    }
}
