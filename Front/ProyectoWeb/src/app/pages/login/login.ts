import { Component, signal, inject } from '@angular/core';
import { LoginRequest } from '../../interfaces/auth';
import { form, required, email, FormField } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth-service';

@Component({
  selector: 'app-login',
  imports: [FormField, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {
  authService = inject(AuthService);
  router = inject(Router);
  loginError = signal(false);
  sending = signal(false);

  loginModel = signal<LoginRequest>({
    email: "",
    password: ""
  });
  loginForm = form(this.loginModel, (schema) => {
    required(schema.email);
    email(schema.email);
    required(schema.password);
  });

  async onLogin(event: Event) {
    this.loginError.set(false)
    event.preventDefault();
    this.sending.set(true);
    try{
      const resultForm = await this.authService.login(this.loginModel());
      if (resultForm) {
        this.router.navigate(["/"]);
      }else{
        this.loginError.set(true);
      }
    }finally{
      this.sending.set(false);
    }
  }
}
