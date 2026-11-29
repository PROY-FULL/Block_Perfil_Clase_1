import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

export const authGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const token = localStorage.getItem('token'); // O usa un servicio de AuthService

  if (token) {
    return true; // Acceso permitido
  } else {
    router.navigate(['/login']); // Redirigir si no hay token
    return false;
  }
};
