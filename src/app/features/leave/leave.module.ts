import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { LeaveRoutingModule } from './leave-routing.module';
import { LeaveApplicationComponent } from './components/leave-application/leave-application.component';
import { MyLeavesComponent } from './components/my-leaves/my-leaves.component';

@NgModule({
  declarations: [
    LeaveApplicationComponent,
    MyLeavesComponent
  ],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    LeaveRoutingModule
  ]
})
export class LeaveModule { }
