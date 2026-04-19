import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule, FormBuilder } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialogModule } from '@angular/material/dialog';
import { DashboardLayoutComponent } from '../../../shared/components/dashboard/dashboard-layout.component';
import { GatePassService } from '../../../core/services/gate-pass.service';

@Component({
  selector: 'app-faculty-dashboard',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, FormsModule,
    MatButtonModule, MatIconModule,
    MatInputModule, MatProgressSpinnerModule,
    MatDialogModule, DashboardLayoutComponent
  ],
  templateUrl: './faculty-dashboard.component.html',
  styleUrl: './faculty-dashboard.component.scss'
})
export class FacultyDashboardComponent implements OnInit {
  navItems = [
  { label: 'Dashboard', icon: 'dashboard', path: '/faculty' },
  { label: 'Pending Requests', icon: 'pending_actions', path: '/faculty' },
];

  pendingPasses: any[] = [];
  isLoading = false;
  actionLoading: number | null = null;
  remarkInputs: { [key: number]: string } = {};

  constructor(private gatePassService: GatePassService) {}

  ngOnInit(): void { this.loadPending(); }

  loadPending(): void {
    this.isLoading = true;
    this.gatePassService.getPendingForFaculty().subscribe({
      next: (data) => { this.pendingPasses = data; this.isLoading = false; },
      error: () => { this.isLoading = false; }
    });
  }
  getHighAlertCount(): number {
    return this.pendingPasses.filter(p => p.isHighAlert).length;
  }
  takeAction(id: number, status: string): void {
    this.actionLoading = id;
    this.gatePassService.facultyAction(id, {
      status,
      remark: this.remarkInputs[id] || ''
    }).subscribe({
      next: () => {
        this.actionLoading = null;
        this.loadPending();
      },
      error: () => { this.actionLoading = null; }
    });
  }

  getAttBadge(pct: number): string {
    if (pct >= 75) return 'badge-success';
    if (pct >= 60) return 'badge-warning';
    return 'badge-danger';
  }
}