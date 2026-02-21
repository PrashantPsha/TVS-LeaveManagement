import { Component, OnInit } from '@angular/core';
import { LeaveService } from '@core/services/leave.service';
import { Router } from '@angular/router';
import { first } from 'rxjs/operators';

@Component({
  selector: 'app-my-leaves',
  templateUrl: './my-leaves.component.html',
  styleUrls: ['./my-leaves.component.scss']
})
export class MyLeavesComponent implements OnInit {
  leaves: any[] = [];
  filteredLeaves: any[] = [];
  loading = false;
  error: string = '';
  selectedStatus = 'all';
  readonly statusColors: any = {
    'PENDING': '#ffc107',
    'APPROVED': '#28a745',
    'REJECTED': '#dc3545',
    'CANCELLED': '#6c757d'
  };

  constructor(
    private leaveService: LeaveService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadMyLeaves();
  }

  loadMyLeaves(): void {
    this.loading = true;
    this.error = '';
    this.leaveService.getMyLeaves().pipe(first()).subscribe({
      next: (data: any) => {
        this.leaves = data;
        this.filterLeaves();
        this.loading = false;
      },
      error: (error: any) => {
        this.error = 'Failed to load leave requests';
        this.loading = false;
      }
    });
  }

  filterLeaves(): void {
    if (this.selectedStatus === 'all') {
      this.filteredLeaves = this.leaves;
    } else {
      this.filteredLeaves = this.leaves.filter(leave => 
        leave.status === this.selectedStatus
      );
    }
  }

  onStatusChange(): void {
    this.filterLeaves();
  }

  editLeave(id: string): void {
    this.router.navigate(['/leave/apply', id]);
  }

  deleteLeave(id: string): void {
    if (confirm('Are you sure you want to delete this leave request?')) {
      this.leaveService.deleteLeaveRequest(id).pipe(first()).subscribe({
        next: () => {
            this.leaves = this.leaves.filter(leave => leave.id !== id);
            this.filterLeaves();
          },
          error: (error: any) => {
            alert('Failed to delete leave request');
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

  newLeaveRequest(): void {
    this.router.navigate(['/leave/apply']);
  }

  reload(): void {
    this.loadMyLeaves();
  }
}
