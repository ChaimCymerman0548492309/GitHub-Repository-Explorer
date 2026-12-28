import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { GitHubSearchResponse } from '../models/repository.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class RepositoryService {
  private readonly http = inject(HttpClient);

  search(keyword: string) {
    // Send the query to our API, not directly to GitHub.
    const params = new HttpParams().set('q', keyword);
    return this.http.get<GitHubSearchResponse>(`${environment.apiBaseUrl}/repositories/search`, { params });
  }
}
