import { Routes } from '@angular/router';
import { authGuard } from './core/auth.guard';
import { LoginComponent } from './features/login/login.component';
import { TeamMembersComponent } from './features/team-members/team-members.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'team-members', component: TeamMembersComponent, canActivate: [authGuard] },
  { path: '', pathMatch: 'full', redirectTo: 'team-members' },
  { path: '**', redirectTo: 'team-members' }
];

