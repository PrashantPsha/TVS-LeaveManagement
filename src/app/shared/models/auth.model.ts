export interface User {
  id: string;
  username: string;
  email: string;
  role: string;
  fullName: string;
}

export interface AuthResponse {
  token: string;
  user: User;
}

export interface LoginRequest {
  email: string;
  password: string;
}
