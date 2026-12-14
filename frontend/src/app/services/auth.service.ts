import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { LoginDto } from '../dtos/login.dto';
import { UserDto } from '../dtos/user.dto';
import { environment } from 'src/environments/environment.prod';

interface LoginResponse {
  token: string;
  user: UserDto;
}

const TOKEN_KEY = 'token';
const USER_KEY = 'user';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private baseUrl = environment.baseUrl;
  user: UserDto | undefined;
  private token: string | undefined;

  constructor(private http: HttpClient) {
    this.loadUserFromStorage();
  }

  login(credentials: LoginDto) {
    return this.http.post<LoginResponse>(`${this.baseUrl}/auth/login`, credentials);
  }

  getCurrentUser() {
    return this.http.get<UserDto>(`${this.baseUrl}/auth/me`);
  }

  getToken(): string | undefined {
    if (this.token && this.isTokenExpired(this.token)) {
      this.logout();
    }
    return this.token;
  }

  async loginAndSetUser(credentials: LoginDto): Promise<void> {
    try {
      const response = await firstValueFrom(this.login(credentials));
      if (!response?.token || !response.user) {
        throw new Error('Invalid login response.');
      }

      this.token = response.token;
      this.user = response.user;
      localStorage.setItem(TOKEN_KEY, response.token);
      localStorage.setItem(USER_KEY, JSON.stringify(response.user));
    } catch (error) {
      console.error('Login failed.', error);
      throw error;
    }
  }

  loadUserFromStorage(): void {
    const token = localStorage.getItem(TOKEN_KEY);
    const user = localStorage.getItem(USER_KEY);
    if (!token || !user || this.isTokenExpired(token)) {
      this.logout();
      return;
    }

    try {
      this.token = token;
      this.user = JSON.parse(user) as UserDto;
    } catch (error) {
      console.error('Failed to parse user from storage:', error);
      this.logout();
    }
  }

  isLoggedIn(): boolean {
    if (!this.user) {
      this.loadUserFromStorage();
    }
    return !!this.user && !!this.getToken();
  }

  logout(): void {
    this.user = undefined;
    this.token = undefined;
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
  }

  // Client-side expiry check is only for UX; the server validates the signature and lifetime.
  private isTokenExpired(token: string): boolean {
    try {
      const payload = JSON.parse(atob(token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')));
      return typeof payload.exp !== 'number' || payload.exp * 1000 <= Date.now();
    } catch {
      return true;
    }
  }
}
