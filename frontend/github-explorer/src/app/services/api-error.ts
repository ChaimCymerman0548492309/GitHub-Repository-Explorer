import { HttpErrorResponse } from '@angular/common/http';

/** Extracts the backend's problem-details message, with a friendly text when it is unreachable. */
export function apiErrorMessage(error: unknown, fallback: string): string {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 0) {
      return 'Cannot reach the server. Please check that the backend is running.';
    }

    const body: unknown = error.error;
    if (typeof body === 'object' && body !== null && 'detail' in body && typeof body.detail === 'string') {
      return body.detail;
    }
  }

  return fallback;
}
