import { Component, OnInit } from '@angular/core';
import { LeaveService } from '@core/services/leave.service';
import { first } from 'rxjs/operators';

@Component({
  selector: 'app-approval',
  templateUrl: './approval.component.html',
  styleUrls: ['./approval.component.scss']
})
export class ApprovalComponent implements OnInit {
  pendingLeaves: any[] = [];
  filteredLeaves: any[] = [];
  loading = false;
  error: string = '';
  selectedLeaveId: string | null = null;
  approvalComments = '';
  isProcessing = false;

  readonly statusColors: any = {
    'PENDING': '#ffc107',
    'APPROVED': '#28a745',
    'REJECTED': '#dc3545',
    'CANCELLED': '#6c757d'
  };

  constructor(
    private leaveService: LeaveService
  ) { }

  ngOnInit(): void {
    this.loadPendingApprovals();
  }

  loadPendingApprovals(): void {
    this.loading = true;
    this.error = '';
    this.leaveService.getPendingApprovals().pipe(first()).subscribe({
      next: (data: any) => {
        this.pendingLeaves = data;
        this.filteredLeaves = data;
        this.loading = false;
      },
      error: (error: any) => {
        this.error = 'Failed to load pending leave approvals';
        this.loading = false;
      }
    });
  }

  selectLeave(leaveId: string): void {
    this.selectedLeaveId = this.selectedLeaveId === leaveId ? null : leaveId;
    this.approvalComments = '';
  }

  approveLeave(leaveId: string): void {
    if (confirm('Are you sure you want to approve this leave request?')) {
      this.isProcessing = true;
      const action = {
        leaveRequestId: leaveId,
        status: 'APPROVED' as const,
        comments: this.approvalComments
      };

      this.leaveService.approveLeave(leaveId, action).pipe(first()).subscribe({
        next: () => {
          this.pendingLeaves = this.pendingLeaves.filter(leave => leave.id !== leaveId);
          this.filteredLeaves = this.filteredLeaves.filter(leave => leave.id !== leaveId);
          this.selectedLeaveId = null;
          this.approvalComments = '';
          this.isProcessing = false;
        },
          error: (error: any) => {
            alert('Failed to approve leave request');
            this.isProcessing = false;
          }
      });
    }
  }

  rejectLeave(leaveId: string): void {
    if (!this.approvalComments.trim()) {
      alert('Please provide comments for rejection');
      return;
    }

    if (confirm('Are you sure you want to reject this leave request?')) {
      this.isProcessing = true;
      const action = {
        leaveRequestId: leaveId,
        status: 'REJECTED' as const,
        comments: this.approvalComments
      };

      this.leaveService.rejectLeave(leaveId, action).pipe(first()).subscribe({
        next: () => {
          this.pendingLeaves = this.pendingLeaves.filter(leave => leave.id !== leaveId);
          this.filteredLeaves = this.filteredLeaves.filter(leave => leave.id !== leaveId);
          this.selectedLeaveId = null;
          this.approvalComments = '';
          this.isProcessing = false;
        },
          error: (error: any) => {
            alert('Failed to reject leave request');
            this.isProcessing = false;
          }
      });
    }
  }

  getStatusBadgeClass(status: string): string {
    return `badge badge-${status.toLowerCase()}`;
  }

  getDaysCount(startDate: string, endDate: string): number {
    const start = new Date(startDate);
    const end = new Date(endDate);
    const diffTime = Math.abs(end.getTime() - start.getTime());
    return Math.ceil(diffTime / (1000 * 60 * 60 * 24)) + 1;
  }

  reload(): void {
    this.loadPendingApprovals();
  }
}
