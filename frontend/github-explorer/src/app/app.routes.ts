import { Routes } from '@angular/router';

import { authGuard } from './auth.guard';

// Search and bookmarks require authentication; everything unknown falls back to search,
// where the guard redirects unauthenticated users to login.
export const routes: Routes = [
  { path: '', redirectTo: 'search', pathMatch: 'full' },
  { path: 'login', loadComponent: () => import('./components/login/login').then((module) => module.LoginComponent) },
  {
    path: 'search',
    canActivate: [authGuard],
    loadComponent: () => import('./components/search/search').then((module) => module.SearchComponent),
  },
  {
    path: 'bookmarks',
    canActivate: [authGuard],
    loadComponent: () => import('./components/bookmarks/bookmarks').then((module) => module.BookmarksComponent),
  },
  { path: '**', redirectTo: 'search' },
];
