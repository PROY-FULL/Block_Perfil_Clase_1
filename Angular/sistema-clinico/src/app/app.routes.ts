import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { Pacientes } from './pages/pacientes/pacientes';
import { Doctores } from './pages/doctores/doctores';
import { Citas } from './pages/citas/citas';
import { Consultas } from './pages/consultas/consultas';
import { Login } from './pages/login/login';
import { authGuard } from './guards/auth-guard';

export const routes: Routes = [
  {
    path: 'login', component: Login
  },
  {
    path: 'home', component: Home,
    canActivate: [authGuard]
  },
  {
    path: 'pacientes', component: Pacientes,
    canActivate: [authGuard]
  },
  {
    path: 'doctores', component: Doctores,
    canActivate: [authGuard]
  },
  {
    path: 'citas', component: Citas,
    canActivate: [authGuard]
  },
  {
    path: 'consultas', component: Consultas,
    canActivate: [authGuard]
  },
  {
    path: '', redirectTo: 'login', pathMatch: 'full'
  },
  {
    path: '**', redirectTo: 'login'
  }
];
