import { Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { finalize, takeUntil } from 'rxjs';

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
  protected readonly savedRepositories = signal<GitHubRepository[]>([]);
  protected readonly bookmarkedIds = computed(() => new Set(this.savedRepositories().map((repository) => repository.id)));
  protected readonly pendingId = signal<number | null>(null);

  ngOnInit(): void {
    this.keyword.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.results.set([]);
      this.searched.set(false);
      this.error.set(null);
    });
    this.loadBookmarks();
  }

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
      // Discard an in-flight response when the user changes the search.
      takeUntil(this.keyword.valueChanges),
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
      next: (repositories) => this.savedRepositories.set(repositories),
      error: (error: unknown) => this.bookmarkError.set(apiErrorMessage(error, 'Could not load bookmarks.')),
    });
  }

  protected addBookmark(repository: GitHubRepository): void {
    if (this.bookmarksLoading() || this.bookmarkError() || this.bookmarkedIds().has(repository.id) ||
        this.pendingId() !== null) {
      return;
    }

    this.pendingId.set(repository.id);
    this.bookmarks.addBookmark(repository).pipe(
      finalize(() => this.pendingId.set(null)),
      takeUntilDestroyed(this.destroyRef),
    ).subscribe({
      next: () => {
        // Reload the authoritative list, including when the API reports an existing bookmark.
        this.loadBookmarks();
        this.snackBar.open('Repository bookmarked.', 'Close', { duration: 3000 });
      },
      error: (error: unknown) => this.snackBar.open(
        apiErrorMessage(error, 'Could not bookmark the repository.'), 'Close', { duration: 5000 },
      ),
    });
  }
}
