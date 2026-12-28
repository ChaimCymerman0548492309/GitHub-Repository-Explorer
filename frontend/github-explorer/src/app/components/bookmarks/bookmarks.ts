import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { GitHubRepository } from '../../models/repository.model';
import { apiErrorMessage } from '../../services/api-error';
import { BookmarkService } from '../../services/bookmark.service';
import { RepositoryCardComponent } from '../repository-card/repository-card';

@Component({
  selector: 'app-bookmarks',
  imports: [
    MatButtonModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    RouterLink,
    RepositoryCardComponent,
  ],
  templateUrl: './bookmarks.html',
})
/**
 * Bookmarks screen (bonus): lists the current user's saved repositories from the
 * backend session store and allows removing them.
 */
export class BookmarksComponent implements OnInit {
  private readonly bookmarks = inject(BookmarkService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly repositories = signal<GitHubRepository[]>([]);
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly pendingIds = signal<Set<number>>(new Set());

  ngOnInit(): void {
    this.loadBookmarks();
  }

  protected loadBookmarks(): void {
    if (this.loading()) {
      return;
    }

    this.error.set(null);
    this.loading.set(true);
    this.bookmarks.getBookmarks().pipe(
      finalize(() => this.loading.set(false)),
      takeUntilDestroyed(this.destroyRef),
    ).subscribe({
      next: (repositories) => this.repositories.set(repositories),
      error: (error: unknown) => this.error.set(apiErrorMessage(error, 'Could not load bookmarks.')),
    });
  }

  /** Removes a bookmark; a 404 means it is already gone, so the list is reloaded. */
  protected removeBookmark(repository: GitHubRepository): void {
    if (this.pendingIds().has(repository.id)) {
      return;
    }

    this.pendingIds.update((ids) => new Set(ids).add(repository.id));
    this.bookmarks.removeBookmark(repository.id).pipe(
      finalize(() => this.pendingIds.update((ids) => {
        const next = new Set(ids);
        next.delete(repository.id);
        return next;
      })),
      takeUntilDestroyed(this.destroyRef),
    ).subscribe({
      next: () => {
        this.repositories.update((items) => items.filter((item) => item.id !== repository.id));
        this.snackBar.open('Bookmark removed.', 'Close', { duration: 3000 });
      },
      error: (error: unknown) => {
        this.snackBar.open(apiErrorMessage(error, 'Could not remove the bookmark.'), 'Close', { duration: 5000 });
        if (error instanceof HttpErrorResponse && error.status === 404) {
          this.loadBookmarks();
        }
      },
    });
  }
}
