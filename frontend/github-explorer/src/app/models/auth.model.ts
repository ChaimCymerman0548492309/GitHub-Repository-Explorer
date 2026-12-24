export interface LoginRequest {
  username: string;
  password: string;
}

export interface AuthenticatedUser {
  id: string;
  username: string;
}

export interface LoginResponse {
  token: string;
  user: AuthenticatedUser;
}
