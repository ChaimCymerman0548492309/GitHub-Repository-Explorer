import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { GitHubSearchResponse } from '../models/repository.model';
import { environment } from '../../environments/environment';

/**
 * Repository search goes through our backend, which calls the GitHub API server-side;
 * the browser never talks to GitHub directly.
 */
@Injectable({ providedIn: 'root' })
export class RepositoryService {
  private readonly http = inject(HttpClient);

  /** Searches repositories by keyword and returns GitHub's complete result objects. */
  search(keyword: string) {
    const params = new HttpParams().set('q', keyword);
    return this.http.get<GitHubSearchResponse>(`${environment.apiBaseUrl}/repositories/search`, { params });
  }
}
