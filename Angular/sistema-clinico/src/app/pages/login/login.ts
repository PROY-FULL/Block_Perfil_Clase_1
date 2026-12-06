import { Component, inject } from '@angular/core';
import { FormsModule, ReactiveFormsModule, FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { Router } from '@angular/router';
import { Authservice } from '../../services/authservice';
@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatSnackBarModule,
    MatButtonModule,
    MatIconModule
  ],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private authService = inject(Authservice);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  loginForm: FormGroup = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]]
  });


  Login(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      this.openSnackBar('Completa un correo válido y una contraseña de al menos 6 caracteres');
      return;
    }

    this.authService.login(this.loginForm.value).subscribe({
      next: (token: string) => {
        console.log(token)
        this.router.navigate(['/home']);
      },
      error: (err) => {
        console.error('Error en login', err);
        const mensaje = typeof err?.error === 'string'
          ? err.error
          : (err?.error?.message ?? 'Credenciales incorrectas');
        this.openSnackBar(mensaje);
      }
    });
  }

  openSnackBar(message: string): void {
    this.snackBar.open(message, 'Cerrar', {
      duration: 3000,
    });
  }
}