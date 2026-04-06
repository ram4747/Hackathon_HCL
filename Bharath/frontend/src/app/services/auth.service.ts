import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';

export interface RegisterDto {
  Name: string;
  Email: string;
  Password: string;
}

export interface LoginDto {
  Email: string;
  Password: string;
}

export interface AuthResponse {
  token?: string;
  message?: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5121/api/auth';
  
  private readonly tokenSignal = signal<string | null>(localStorage.getItem('token'));
  readonly userRole = signal<string | null>(null);
  
  readonly isAuthenticated = computed(() => !!this.tokenSignal());
  readonly token = computed(() => this.tokenSignal());

  constructor() {
    this.decodeRole();
  }

  private decodeRole() {
    const token = this.tokenSignal();
    if (token) {
      try {
        const payload = JSON.parse(atob(token.split('.')[1]));
        // mapping ClaimTypes.Role which often shows as 'role' or the full URI in decoded JWT
        const role = payload.role || payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
        this.userRole.set(role);
      } catch {
        this.userRole.set(null);
      }
    } else {
      this.userRole.set(null);
    }
  }

  register(dto: RegisterDto): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, dto);
  }

  login(dto: LoginDto): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, dto).pipe(
      tap(response => {
        if (response.token) {
          localStorage.setItem('token', response.token);
          this.tokenSignal.set(response.token);
          this.decodeRole();
        }
      })
    );
  }

  logout(): void {
    localStorage.removeItem('token');
    this.tokenSignal.set(null);
    this.userRole.set(null);
  }

  getSecureData(): Observable<string> {
    return this.http.get(`${this.apiUrl}/secure`, { responseType: 'text' });
  }

  getAdminData(): Observable<string> {
    return this.http.get(`${this.apiUrl}/admin`, { responseType: 'text' });
  }
}
