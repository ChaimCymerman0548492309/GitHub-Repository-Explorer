import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { tap } from 'rxjs';

import { LoginRequest, LoginResponse } from '../models/auth.model';
import { environment } from '../../environments/environment';

const TOKEN_KEY = 'github-explorer-token';

/**
 * Owns the client side of the JWT flow: login stores the token in sessionStorage
 * (cleared when the tab session ends), getToken drops an expired token, and logout
 * removes it. The token itself is only decoded here to check expiry, never trusted.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly token = signal(sessionStorage.getItem(TOKEN_KEY));

  readonly isAuthenticated = computed(() => this.token() !== null);

  constructor() {
    this.getToken();
  }

  /** Authenticates against the backend and stores the returned JWT for this session. */
  login(request: LoginRequest) {
    return this.http.post<LoginResponse>(`${environment.apiBaseUrl}/auth/login`, request).pipe(
      tap(({ token }) => {
        sessionStorage.setItem(TOKEN_KEY, token);
        this.token.set(token);
      }),
    );
  }

  /** Returns the stored token, or null after clearing it if it has expired. */
  getToken(): string | null {
    const token = this.token();
    if (token && !this.isUnexpiredToken(token)) {
      this.logout();
      return null;
    }

    return token;
  }

  /** Ends the local session; server-side bookmarks survive until the backend restarts. */
  logout(): void {
    sessionStorage.removeItem(TOKEN_KEY);
    this.token.set(null);
  }

  private isUnexpiredToken(token: string): boolean {
    const parts = token.split('.');
    if (parts.length !== 3 || !parts[1]) {
      return false;
    }

    try {
      const base64 = parts[1].replace(/-/g, '+').replace(/_/g, '/');
      const payload: unknown = JSON.parse(atob(base64.padEnd(Math.ceil(base64.length / 4) * 4, '=')));
      return (
        typeof payload === 'object' &&
        payload !== null &&
        'exp' in payload &&
        typeof payload.exp === 'number' &&
        payload.exp * 1000 > Date.now()
      );
    } catch (error) {
      if (error instanceof SyntaxError || (error instanceof DOMException && error.name === 'InvalidCharacterError')) {
        return false;
      }

      throw error;
    }
  }
}
