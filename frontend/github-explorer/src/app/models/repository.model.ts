export type JsonValue =
  | string
  | number
  | boolean
  | null
  | JsonValue[]
  | { [key: string]: JsonValue | undefined };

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
  forks_count?: number | null;
  language: string | null;
  owner: GitHubOwner;
  [key: string]: JsonValue | undefined;
}

export interface GitHubSearchResponse {
  total_count: number;
  incomplete_results: boolean;
  items: GitHubRepository[];
  [key: string]: JsonValue;
}
