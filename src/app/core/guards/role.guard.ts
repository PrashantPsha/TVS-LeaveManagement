import { Injectable } from '@angular/core';
import {
  Router,
  CanActivate,
  ActivatedRouteSnapshot,
  RouterStateSnapshot
} from '@angular/router';
import { AuthService } from '../services/auth.service';

@Injectable({
  providedIn: 'root'
})
export class RoleGuard implements CanActivate {
  constructor(
    private router: Router,
    private authService: AuthService
  ) { }

  canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): boolean {
    const currentUser = this.authService.currentUserValue;

    if (!currentUser || !this.authService.isAuthenticated()) {
      this.router.navigate(['/login']);
      return false;
    }

    if (route.data['requiredRole']) {
      if (currentUser.role === route.data['requiredRole']) {
        return true;
      }
      this.router.navigate(['/unauthorized']);
      return false;
    }

    return true;
  }
}
