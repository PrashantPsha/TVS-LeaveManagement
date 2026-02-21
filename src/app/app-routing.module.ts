import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from '@core/guards/auth.guard';

const routes: Routes = [
  {
    path: 'login',
    loadChildren: () => import('@features/auth/auth.module').then(m => m.AuthModule)
  },
  {
    path: 'leave',
    loadChildren: () => import('@features/leave/leave.module').then(m => m.LeaveModule),
    canActivate: [AuthGuard]
  },
  {
    path: 'approval',
    loadChildren: () => import('@features/approval/approval.module').then(m => m.ApprovalModule),
    canActivate: [AuthGuard]
  },
  {
    path: '',
    redirectTo: '/leave/my-leaves',
    pathMatch: 'full'
  },
  {
    path: '**',
    redirectTo: '/leave/my-leaves'
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes, {
    useHash: false,
    enableTracing: false
  })],
  exports: [RouterModule]
})
export class AppRoutingModule { }
