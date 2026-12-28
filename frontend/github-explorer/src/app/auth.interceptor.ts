import { DOCUMENT } from '@angular/common';
import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

import { environment } from '../environments/environment';
import { AuthService } from './services/auth.service';

/**
 * Attaches the JWT as a bearer token, but only to requests for the configured backend
 * API (never to third-party URLs and never to the login request itself). A 401 from the
 * backend means the session is no longer valid, so it logs out and returns to login.
 */
export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const document = inject(DOCUMENT);
  const base = new URL(environment.apiBaseUrl, document.baseURI);
  const url = new URL(request.url, document.baseURI);
  const basePath = base.pathname.replace(/\/+$/, '');
  const isBackend = url.origin === base.origin &&
    (url.pathname === basePath || url.pathname.startsWith(`${basePath}/`));

  if (!isBackend) {
    return next(request);
  }

  const isLogin = url.pathname === `${basePath}/auth/login`;
  const auth = inject(AuthService);
  const router = inject(Router);
  const token = isLogin ? null : auth.getToken();
  const authorized = token
    ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : request;

  return next(authorized).pipe(
    catchError((error: unknown) => {
      if (!isLogin && error instanceof HttpErrorResponse && error.status === 401) {
        auth.logout();
        void router.navigateByUrl('/login');
      }
      return throwError(() => error);
    }),
  );
};
