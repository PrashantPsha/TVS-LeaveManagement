namespace LeaveManagementSystem.Domain.Entities;

public class Leave
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public LeaveType LeaveType { get; set; }
    public string Reason { get; set; } = string.Empty;
    public LeaveStatus Status { get; set; }
    public DateTime AppliedDate { get; set; }
    public int? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
}

public enum LeaveType
{
    Sick,
    Casual,
    Earned
}

public enum LeaveStatus
{
    Pending,
    Approved,
    Rejected
}