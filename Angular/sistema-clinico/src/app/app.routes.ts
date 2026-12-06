import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { Pacientes } from './pages/pacientes/pacientes';
import { Doctores } from './pages/doctores/doctores';
import { Citas } from './pages/citas/citas';
import { Consultas } from './pages/consultas/consultas';
import { Login } from './pages/login/login';
import { authGuard } from './guards/auth-guard';
import { Navbar } from './shared/navbar/navbar';

export const routes: Routes = [
  { path: 'login', component: Login },
  {
    path: '',
    component: Navbar,
    canActivate: [authGuard],
    children: [
      { path: 'home', component: Home },
      { path: 'doctores', component: Doctores },
      { path: 'pacientes', component: Pacientes },
      { path: 'citas', component: Citas },
      { path: 'consultas', component: Consultas },
      { path: '', redirectTo: 'home', pathMatch: 'full' }
    ]
  },
  { path: '**', redirectTo: 'login' }
  /*{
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
}*/
];
