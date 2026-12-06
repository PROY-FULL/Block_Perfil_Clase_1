import { HttpClient } from '@angular/common/http';
import { inject, Injectable, Service } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
export interface LoginResponse {
  token: string;
}

@Injectable({
  providedIn: 'root'
})
export class Authservice {
  private http = inject(HttpClient);
  private router = inject(Router);
  private apiUrl = 'https://localhost:7137/api';

  login(credentials: { email: string; password: string }) {
    console.log(credentials);
    return this.http
      .post(`${this.apiUrl}/Login/login`, credentials, { responseType: 'text' })
      .pipe(
        tap((token: string) => {
          console.log(token)
          if (token) {
            localStorage.setItem('token', token);
          }
        })
      );
  }

  salir() {
    localStorage.removeItem('token');
    this.router.navigate(['/login']);
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('token');
  }
}