import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from './services/auth.service';

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  // The guard handles navigation; the backend still validates every token.
  return auth.getToken() ? true : inject(Router).createUrlTree(['/login']);
};
