import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { LeaveService } from '@core/services/leave.service';
import { AuthService } from '@core/services/auth.service';
import { first } from 'rxjs/operators';

@Component({
  selector: 'app-leave-application',
  templateUrl: './leave-application.component.html',
  styleUrls: ['./leave-application.component.scss']
})
export class LeaveApplicationComponent implements OnInit {
  leaveForm!: FormGroup;
  loading = false;
  submitted = false;
  error: string = '';
  success: string = '';
  leaveTypes: any[] = [];
  minDate: string = '';
  isEditMode = false;
  leaveId: string = '';
  leaveBalance: any = {};

  constructor(
    private formBuilder: FormBuilder,
    private leaveService: LeaveService,
    private authService: AuthService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.initializeForm();
    this.loadLeaveTypes();
    this.loadLeaveBalance();
    this.setMinDate();
    this.checkEditMode();
  }

  initializeForm(): void {
    this.leaveForm = this.formBuilder.group({
      leaveType: ['', Validators.required],
      startDate: ['', Validators.required],
      endDate: ['', Validators.required],
      reason: ['', [Validators.required, Validators.minLength(10)]]
    });
  }

  checkEditMode(): void {
    this.leaveId = this.route.snapshot.params['id'];
    if (this.leaveId) {
      this.isEditMode = true;
      this.loadLeaveDetails();
    }
  }

  loadLeaveDetails(): void {
    this.leaveService.getLeaveById(this.leaveId).pipe(first()).subscribe({
      next: (data: any) => {
        this.leaveForm.patchValue({
          leaveType: data.leaveType,
          startDate: data.startDate,
          endDate: data.endDate,
          reason: data.reason
        });
      },
      error: (error: any) => {
        this.error = 'Failed to load leave details';
      }
    });
  }

  loadLeaveTypes(): void {
    this.leaveService.getLeaveTypes().pipe(first()).subscribe({
      next: (data: any) => {
        this.leaveTypes = data;
      },
      error: (error: any) => {
        console.error('Failed to load leave types', error);
      }
    });
  }

  loadLeaveBalance(): void {
    this.leaveService.getLeaveBalance().pipe(first()).subscribe({
      next: (data: any) => {
        this.leaveBalance = data;
      },
      error: (error: any) => {
        console.error('Failed to load leave balance', error);
      }
    });
  }

  setMinDate(): void {
    const today = new Date();
    this.minDate = today.toISOString().split('T')[0];
  }

  get f() { return this.leaveForm.controls; }

  onSubmit(): void {
    this.submitted = true;
    this.error = '';
    this.success = '';

    if (this.leaveForm.invalid) {
      return;
    }

    this.loading = true;
    const currentUser = this.authService.currentUserValue;
    const leaveRequest = {
      employeeId: currentUser?.id || '',
      ...this.leaveForm.value
    };

    const request = this.isEditMode 
      ? this.leaveService.updateLeaveRequest(this.leaveId, leaveRequest)
      : this.leaveService.createLeaveRequest(leaveRequest);

    request.pipe(first()).subscribe({
      next: (data: any) => {
        this.success = this.isEditMode 
          ? 'Leave request updated successfully!'
          : 'Leave request submitted successfully!';
        this.loading = false;
        setTimeout(() => {
          this.router.navigate(['/leave/my-leaves']);
        }, 1500);
      },
      error: (error: any) => {
        this.error = error?.error?.message || 'Failed to submit leave request';
        this.loading = false;
      }
    });
  }

  onReset(): void {
    this.submitted = false;
    this.leaveForm.reset();
  }
}
