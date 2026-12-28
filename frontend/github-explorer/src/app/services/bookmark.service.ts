import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { GitHubRepository } from '../models/repository.model';
import { environment } from '../../environments/environment';

/**
 * Bookmarks API client. The backend keys bookmarks by the user ID in the JWT, so no
 * user identifier is ever sent from the client; the whole repository object is saved.
 */
@Injectable({ providedIn: 'root' })
export class BookmarkService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiBaseUrl}/bookmarks`;

  getBookmarks() {
    return this.http.get<GitHubRepository[]>(this.url);
  }

  addBookmark(repository: GitHubRepository) {
    return this.http.post<void>(this.url, repository);
  }

  removeBookmark(repositoryId: number) {
    return this.http.delete<void>(`${this.url}/${repositoryId}`);
  }
}
