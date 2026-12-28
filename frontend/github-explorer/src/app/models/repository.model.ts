// The index signatures keep every field GitHub returned, not only the ones the UI
// displays, so bookmarking a result stores the complete repository object.
export type JsonValue =
  | string
  | number
  | boolean
  | null
  | JsonValue[]
  | { [key: string]: JsonValue };

export interface GitHubOwner {
  login: string;
  avatar_url: string;
  [key: string]: JsonValue;
}

export interface GitHubRepository {
  id: number;
  name: string;
  full_name: string;
  description: string | null;
  html_url: string;
  stargazers_count: number;
  language: string | null;
  owner: GitHubOwner;
  [key: string]: JsonValue;
}

export interface GitHubSearchResponse {
  total_count: number;
  incomplete_results: boolean;
  items: GitHubRepository[];
  [key: string]: JsonValue;
}
