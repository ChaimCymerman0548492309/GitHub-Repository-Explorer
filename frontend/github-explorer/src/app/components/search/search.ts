import { Component, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { finalize } from 'rxjs';

import { GitHubRepository } from '../../models/repository.model';
import { apiErrorMessage } from '../../services/api-error';
import { BookmarkService } from '../../services/bookmark.service';
import { RepositoryService } from '../../services/repository.service';
import { RepositoryCardComponent } from '../repository-card/repository-card';

@Component({
  selector: 'app-search',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    RepositoryCardComponent,
  ],
  templateUrl: './search.html',
})
/**
 * Search screen: runs server-side repository searches (button or Enter) and shows the
 * results as a gallery of cards. Existing bookmarks are loaded up front so cards can
 * show their bookmarked state and duplicates are prevented in the UI as well.
 */
export class SearchComponent implements OnInit {
  private readonly repositories = inject(RepositoryService);
  private readonly bookmarks = inject(BookmarkService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly keyword = new FormControl('', { nonNullable: true, validators: [Validators.required] });
  protected readonly results = signal<GitHubRepository[]>([]);
  protected readonly searched = signal(false);
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly bookmarksLoading = signal(false);
  protected readonly bookmarkError = signal<string | null>(null);
  protected readonly bookmarkedIds = signal<Set<number>>(new Set());
  protected readonly pendingIds = signal<Set<number>>(new Set());

  ngOnInit(): void {
    this.loadBookmarks();
  }

  /** Searches by the trimmed keyword; an empty keyword is a validation error, not a request. */
  protected search(): void {
    if (this.loading()) {
      return;
    }

    const keyword = this.keyword.value.trim();
    if (!keyword) {
      this.keyword.setErrors({ required: true });
      this.keyword.markAsTouched();
      return;
    }

    this.results.set([]);
    this.error.set(null);
    this.searched.set(true);
    this.loading.set(true);
    this.repositories.search(keyword).pipe(
      finalize(() => this.loading.set(false)),
      takeUntilDestroyed(this.destroyRef),
    ).subscribe({
      next: (response) => this.results.set(response.items),
      error: (error: unknown) => this.error.set(apiErrorMessage(error, 'Could not search repositories.')),
    });
  }

  protected loadBookmarks(): void {
    if (this.bookmarksLoading()) {
      return;
    }

    this.bookmarkError.set(null);
    this.bookmarksLoading.set(true);
    this.bookmarks.getBookmarks().pipe(
      finalize(() => this.bookmarksLoading.set(false)),
      takeUntilDestroyed(this.destroyRef),
    ).subscribe({
      next: (repositories) => this.bookmarkedIds.set(new Set(repositories.map((repository) => repository.id))),
      error: (error: unknown) => this.bookmarkError.set(apiErrorMessage(error, 'Could not load bookmark status.')),
    });
  }

  /** Bookmarks the complete repository object; pendingIds blocks double-clicks per card. */
  protected addBookmark(repository: GitHubRepository): void {
    if (this.bookmarksLoading() || this.bookmarkError() || this.bookmarkedIds().has(repository.id) ||
        this.pendingIds().has(repository.id)) {
      return;
    }

    this.pendingIds.update((ids) => new Set(ids).add(repository.id));
    this.bookmarks.addBookmark(repository).pipe(
      finalize(() => this.pendingIds.update((ids) => {
        const next = new Set(ids);
        next.delete(repository.id);
        return next;
      })),
      takeUntilDestroyed(this.destroyRef),
    ).subscribe({
      next: () => {
        this.bookmarkedIds.update((ids) => new Set(ids).add(repository.id));
        this.snackBar.open('Repository bookmarked.', 'Close', { duration: 3000 });
      },
      error: (error: unknown) => this.snackBar.open(
        apiErrorMessage(error, 'Could not bookmark the repository.'), 'Close', { duration: 5000 },
      ),
    });
  }
}
