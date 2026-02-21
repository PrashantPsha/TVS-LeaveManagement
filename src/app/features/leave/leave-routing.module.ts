import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LeaveApplicationComponent } from './components/leave-application/leave-application.component';
import { MyLeavesComponent } from './components/my-leaves/my-leaves.component';
import { AuthGuard } from '@core/guards/auth.guard';

const routes: Routes = [
  {
    path: 'apply',
    component: LeaveApplicationComponent,
    canActivate: [AuthGuard]
  },
  {
    path: 'apply/:id',
    component: LeaveApplicationComponent,
    canActivate: [AuthGuard]
  },
  {
    path: 'my-leaves',
    component: MyLeavesComponent,
    canActivate: [AuthGuard]
  },
  {
    path: '',
    redirectTo: 'my-leaves',
    pathMatch: 'full'
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class LeaveRoutingModule { }
