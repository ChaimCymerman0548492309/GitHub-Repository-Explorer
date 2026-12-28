import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { tap } from 'rxjs';

import { LoginRequest, LoginResponse } from '../models/auth.model';
import { environment } from '../../environments/environment';

const TOKEN_KEY = 'github-explorer-token';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly token = signal(sessionStorage.getItem(TOKEN_KEY));

  readonly isAuthenticated = computed(() => this.token() !== null);

  constructor() {
    this.getToken();
  }

  login(request: LoginRequest) {
    return this.http.post<LoginResponse>(`${environment.apiBaseUrl}/auth/login`, request).pipe(
      tap(({ token }) => {
        sessionStorage.setItem(TOKEN_KEY, token);
        this.token.set(token);
      }),
    );
  }

  getToken(): string | null {
    const token = this.token();
    if (token && !this.isUnexpiredToken(token)) {
      this.logout();
      return null;
    }

    return token;
  }

  logout(): void {
    sessionStorage.removeItem(TOKEN_KEY);
    this.token.set(null);
  }

  private isUnexpiredToken(token: string): boolean {
    // This is only a local expiry check; the backend validates the JWT signature and claims.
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
