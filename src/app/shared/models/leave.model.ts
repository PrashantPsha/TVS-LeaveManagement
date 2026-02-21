export interface LeaveRequest {
  id?: string;
  employeeId: string;
  leaveType: string;
  startDate: string;
  endDate: string;
  reason: string;
  status?: string;
  createdDate?: string;
}

export interface LeaveResponse {
  id: string;
  employeeId: string;
  employeeName: string;
  leaveType: string;
  startDate: string;
  endDate: string;
  reason: string;
  status: string;
  createdDate: string;
  approvedBy?: string;
  approvalDate?: string;
}

export interface LeaveType {
  id: string;
  name: string;
  allowedDays: number;
}
