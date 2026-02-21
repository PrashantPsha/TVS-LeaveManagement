import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { ApprovalRoutingModule } from './approval-routing.module';
import { ApprovalComponent } from './components/approval/approval.component';

@NgModule({
  declarations: [
    ApprovalComponent
  ],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    ApprovalRoutingModule
  ]
})
export class ApprovalModule { }
