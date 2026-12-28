import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from './services/auth.service';

/**
 * Route guard for the search and bookmarks screens: without an unexpired JWT in
 * session storage the user is redirected to login. This is only a UX gate; the API
 * independently validates the token on every request.
 */
export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  return auth.getToken() ? true : inject(Router).createUrlTree(['/login']);
};
