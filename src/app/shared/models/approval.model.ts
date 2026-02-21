export interface ApprovalRequest {
  id: string;
  employeeId: string;
  employeeName: string;
  leaveType: string;
  startDate: string;
  endDate: string;
  reason: string;
  status: string;
  createdDate: string;
}

export interface ApprovalAction {
  leaveRequestId: string;
  status: 'APPROVED' | 'REJECTED';
  comments?: string;
}
