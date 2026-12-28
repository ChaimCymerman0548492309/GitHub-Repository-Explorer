import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { GitHubRepository } from '../models/repository.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class BookmarkService {
  private readonly http = inject(HttpClient);
  // The server identifies the user from the JWT and owns the bookmark state.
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
