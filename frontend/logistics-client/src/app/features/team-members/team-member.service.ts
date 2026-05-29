import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../../core/api.config';
import { TeamMember, TeamMemberRequest } from './team-member.model';

@Injectable({ providedIn: 'root' })
export class TeamMemberService {
  private readonly http = inject(HttpClient);
  private readonly url = `${API_BASE_URL}/team-members`;

  getAll(): Observable<TeamMember[]> {
    return this.http.get<TeamMember[]>(this.url);
  }

  create(request: TeamMemberRequest): Observable<TeamMember> {
    return this.http.post<TeamMember>(this.url, request);
  }

  update(id: number, request: TeamMemberRequest): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}

