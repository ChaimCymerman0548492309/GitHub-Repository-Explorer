import { DecimalPipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';

import { GitHubRepository } from '../../models/repository.model';

@Component({
  selector: 'app-repository-card',
  imports: [DecimalPipe, MatButtonModule, MatCardModule],
  templateUrl: './repository-card.html',
  styleUrl: './repository-card.css',
})
export class RepositoryCardComponent {
  readonly repository = input.required<GitHubRepository>();
  // The same card adds bookmarks in search and removes them on the bookmarks screen.
  readonly mode = input<'bookmark' | 'remove'>('bookmark');
  readonly bookmarked = input(false);
  readonly disabled = input(false);
  readonly busy = input(false);
  readonly actionSelected = output<GitHubRepository>();
}
