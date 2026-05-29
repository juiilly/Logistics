import { Injectable } from '@angular/core';
import { TeamMember } from './team-member.model';

@Injectable({ providedIn: 'root' })
export class ExportService {
  exportExcel(members: TeamMember[]): void {
    const rows = this.tableRows(members);
    const html = `<table>${rows.map(row => `<tr>${row.map(cell => `<td>${this.escape(cell)}</td>`).join('')}</tr>`).join('')}</table>`;
    this.download(`logistics-team-${this.today()}.xls`, 'application/vnd.ms-excel', html);
  }

  exportWord(members: TeamMember[]): void {
    const rows = this.tableRows(members);
    const html = `
      <html><body>
      <h1>Logistics Team Members</h1>
      <table border="1" cellspacing="0" cellpadding="6">
      ${rows.map(row => `<tr>${row.map(cell => `<td>${this.escape(cell)}</td>`).join('')}</tr>`).join('')}
      </table>
      </body></html>`;
    this.download(`logistics-team-${this.today()}.doc`, 'application/msword', html);
  }

  exportPdf(members: TeamMember[]): void {
    const rows = this.tableRows(members);
    const htmlRows = rows.map((row, index) => {
      const tag = index === 0 ? 'th' : 'td';
      return `<tr>${row.map(cell => `<${tag}>${this.escape(cell)}</${tag}>`).join('')}</tr>`;
    }).join('');
    const printWindow = window.open('', '_blank', 'width=1000,height=700');
    if (!printWindow) {
      return;
    }

    printWindow.document.write(`
      <html>
      <head>
        <title>Logistics Team Members</title>
        <style>
          body { font-family: Arial, sans-serif; padding: 24px; color: #17202a; }
          table { width: 100%; border-collapse: collapse; }
          th, td { border: 1px solid #d7dde5; padding: 8px; text-align: left; vertical-align: top; }
          th { background: #f4f7fb; }
        </style>
      </head>
      <body>
        <h1>Logistics Team Members</h1>
        <table>${htmlRows}</table>
      </body>
      </html>`);
    printWindow.document.close();
    printWindow.focus();
    printWindow.print();
  }

  private tableRows(members: TeamMember[]): string[][] {
    return [
      ['Name', 'Emails', 'Contacts', 'Addresses'],
      ...members.map(member => [
        member.name,
        member.emails.join(', '),
        member.contacts.join(', '),
        member.addresses.join(' | ')
      ])
    ];
  }

  private download(fileName: string, mimeType: string, content: string): void {
    const blob = new Blob([content], { type: `${mimeType};charset=utf-8` });
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = fileName;
    link.click();
    URL.revokeObjectURL(link.href);
  }

  private escape(value: string): string {
    return value.replace(/[&<>"']/g, char => ({
      '&': '&amp;',
      '<': '&lt;',
      '>': '&gt;',
      '"': '&quot;',
      "'": '&#39;'
    }[char] ?? char));
  }

  private today(): string {
    return new Date().toISOString().slice(0, 10);
  }
}
