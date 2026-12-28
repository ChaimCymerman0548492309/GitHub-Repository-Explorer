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
/**
 * One repository in the gallery: name, owner avatar and a bookmark/remove action.
 * The same card serves the search results ('bookmark') and the bookmarks screen ('remove').
 */
export class RepositoryCardComponent {
  readonly repository = input.required<GitHubRepository>();
  readonly mode = input<'bookmark' | 'remove'>('bookmark');
  readonly bookmarked = input(false);
  readonly disabled = input(false);
  readonly busy = input(false);
  readonly actionSelected = output<GitHubRepository>();
}
