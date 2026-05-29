import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ExportService } from './export.service';
import { TeamMember, TeamMemberRequest } from './team-member.model';
import { TeamMemberService } from './team-member.service';

@Component({
  selector: 'app-team-members',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './team-members.component.html',
  styleUrl: './team-members.component.css'
})
export class TeamMembersComponent implements OnInit {
  private readonly teamMemberService = inject(TeamMemberService);
  private readonly exportService = inject(ExportService);

  members: TeamMember[] = [];
  form: TeamMemberRequest = this.emptyForm();
  editingMember: TeamMember | null = null;
  modalOpen = false;
  loading = false;
  saving = false;
  error = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.teamMemberService.getAll().subscribe({
      next: members => {
        this.members = members;
        this.loading = false;
      },
      error: () => {
        this.error = 'Could not load team members from the API.';
        this.loading = false;
      }
    });
  }

  openAdd(): void {
    this.editingMember = null;
    this.form = this.emptyForm();
    this.modalOpen = true;
  }

  openEdit(member: TeamMember): void {
    this.editingMember = member;
    this.form = {
      name: member.name,
      emails: member.emails.length ? [...member.emails] : [''],
      contacts: member.contacts.length ? [...member.contacts] : [''],
      addresses: member.addresses.length ? [...member.addresses] : ['']
    };
    this.modalOpen = true;
  }

  closeModal(): void {
    this.modalOpen = false;
    this.saving = false;
  }

  addEntry(field: 'emails' | 'contacts' | 'addresses'): void {
    this.form[field].push('');
  }

  removeEntry(field: 'emails' | 'contacts' | 'addresses', index: number): void {
    if (this.form[field].length === 1) {
      this.form[field][0] = '';
      return;
    }

    this.form[field].splice(index, 1);
  }

  save(): void {
    if (!this.form.name.trim()) {
      this.error = 'Name is required.';
      return;
    }

    this.saving = true;
    this.error = '';
    const request = this.cleanForm();
    const action = this.editingMember
      ? this.teamMemberService.update(this.editingMember.id, request)
      : this.teamMemberService.create(request);

    (action as any).subscribe({
      next: () => {
        this.closeModal();
        this.load();
      },
      error: () => {
        this.error = 'Save failed. Check the API and database connection.';
        this.saving = false;
      }
    });
  }

  delete(member: TeamMember): void {
    if (!confirm(`Delete ${member.name}?`)) {
      return;
    }

    this.teamMemberService.delete(member.id).subscribe({
      next: () => this.load(),
      error: () => this.error = 'Delete failed.'
    });
  }

  exportExcel(): void {
    this.exportService.exportExcel(this.members);
  }

  exportWord(): void {
    this.exportService.exportWord(this.members);
  }

  exportPdf(): void {
    this.exportService.exportPdf(this.members);
  }

  trackByIndex(index: number): number {
    return index;
  }

  private emptyForm(): TeamMemberRequest {
    return {
      name: '',
      emails: [''],
      contacts: [''],
      addresses: ['']
    };
  }

  private cleanForm(): TeamMemberRequest {
    return {
      name: this.form.name.trim(),
      emails: this.cleanList(this.form.emails),
      contacts: this.cleanList(this.form.contacts),
      addresses: this.cleanList(this.form.addresses)
    };
  }

  private cleanList(values: string[]): string[] {
    return values.map(value => value.trim()).filter(Boolean);
  }
}
