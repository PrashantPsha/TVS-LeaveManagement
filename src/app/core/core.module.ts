import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from './services/auth.service';
import { LeaveService } from './services/leave.service';

@NgModule({
  imports: [CommonModule],
  providers: [
    AuthService,
    LeaveService
  ]
})
export class CoreModule { }
