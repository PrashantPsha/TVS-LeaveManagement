import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { LeaveRequest, LeaveResponse } from '@shared/models/leave.model';
import { ApprovalAction } from '@shared/models/approval.model';
import { environment } from '@environments/environment';

@Injectable({
  providedIn: 'root'
})
export class LeaveService {

  constructor(private http: HttpClient) { }

  createLeaveRequest(request: LeaveRequest): Observable<LeaveResponse> {
    return this.http.post<LeaveResponse>(`${environment.apiUrl}/leave/request`, request);
  }

  getMyLeaves(): Observable<LeaveResponse[]> {
    return this.http.get<LeaveResponse[]>(`${environment.apiUrl}/leave/my-leaves`);
  }

  getLeaveById(id: string): Observable<LeaveResponse> {
    return this.http.get<LeaveResponse>(`${environment.apiUrl}/leave/${id}`);
  }

  updateLeaveRequest(id: string, request: LeaveRequest): Observable<LeaveResponse> {
    return this.http.put<LeaveResponse>(`${environment.apiUrl}/leave/${id}`, request);
  }

  deleteLeaveRequest(id: string): Observable<any> {
    return this.http.delete(`${environment.apiUrl}/leave/${id}`);
  }

  getPendingApprovals(): Observable<LeaveResponse[]> {
    return this.http.get<LeaveResponse[]>(`${environment.apiUrl}/leave/pending-approvals`);
  }

  approveLeave(id: string, action: ApprovalAction): Observable<LeaveResponse> {
    return this.http.post<LeaveResponse>(`${environment.apiUrl}/leave/${id}/approve`, action);
  }

  rejectLeave(id: string, action: ApprovalAction): Observable<LeaveResponse> {
    return this.http.post<LeaveResponse>(`${environment.apiUrl}/leave/${id}/reject`, action);
  }

  getLeaveTypes(): Observable<any[]> {
    return this.http.get<any[]>(`${environment.apiUrl}/leave/types`);
  }

  getLeaveBalance(): Observable<any> {
    return this.http.get(`${environment.apiUrl}/leave/balance`);
  }
}
