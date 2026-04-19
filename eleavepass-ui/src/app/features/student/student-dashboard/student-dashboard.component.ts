import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { DashboardLayoutComponent } from '../../../shared/components/dashboard/dashboard-layout.component';
import { GatePassService } from '../../../core/services/gate-pass.service';
import { AuthService } from '../../../core/services/auth.service';
import { StudentService } from '../../../core/services/student.service';

@Component({
  selector: 'app-student-dashboard',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule,
    MatButtonModule, MatIconModule, MatInputModule,
    MatSelectModule, MatDatepickerModule,
    MatNativeDateModule, MatProgressSpinnerModule,
    DashboardLayoutComponent
  ],
  templateUrl: './student-dashboard.component.html',
  styleUrl: './student-dashboard.component.scss'
})
export class StudentDashboardComponent implements OnInit {
  navItems = [
    { label: 'Dashboard', icon: 'dashboard', path: '/student' },
    { label: 'My Requests', icon: 'assignment', path: '/student' },
  ];

  passes: any[] = [];
  studentDetail: any = null;
  isLoading = false;
  showForm = false;
  submitLoading = false;
  successMsg = '';
  errorMsg = '';
  minDate = new Date();

  requestForm!: FormGroup;

  reasons = [
    'Medical appointment',
    'Family emergency',
    'Bank work',
    'Government office',
    'Personal work',
    'Other'
  ];

  constructor(
    private fb: FormBuilder,
    private gatePassService: GatePassService,
    private studentService: StudentService,
    public authService: AuthService
  ) {
    this.requestForm = this.fb.group({
      reason: ['', Validators.required],
      destination: ['', Validators.required],
      leaveDate: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading = true;
    const user = this.authService.getUser();

    if (user?.studentId) {
      this.studentService.getById(user.studentId).subscribe({
        next: (data) => { this.studentDetail = data; },
        error: () => {}
      });
    }

    this.gatePassService.getMyPasses().subscribe({
      next: (data) => { this.passes = data; this.isLoading = false; },
      error: () => { this.isLoading = false; }
    });
  }

  submitRequest(): void {
    if (this.requestForm.invalid) return;
    this.submitLoading = true;
    this.errorMsg = '';

    this.gatePassService.createPass(this.requestForm.value).subscribe({
      next: () => {
        this.submitLoading = false;
        this.showForm = false;
        this.successMsg = 'Gate pass request submitted successfully!';
        this.requestForm.reset();
        this.loadData();
        setTimeout(() => this.successMsg = '', 3000);
      },
      error: (err) => {
        this.submitLoading = false;
        this.errorMsg = err.error?.message || 'Failed to submit request';
      }
    });
  }

  getStatusClass(status: string): string {
    if (status === 'Approved') return 'badge-success';
    if (status === 'Rejected') return 'badge-danger';
    if (status === 'FacultyApproved') return 'badge-info';
    return 'badge-warning';
  }

  getStatusLabel(status: string): string {
    if (status === 'FacultyApproved') return 'Faculty Approved';
    return status;
  }

  get totalRequests() { return this.passes.length; }
  get approvedCount() { return this.passes.filter(p => p.status === 'Approved').length; }
  get pendingCount() { return this.passes.filter(p => p.status === 'Pending').length; }
  get overallAttendance(): number {
    if (!this.studentDetail?.attendance?.length) return 0;
    const total = this.studentDetail.attendance.reduce(
      (sum: number, a: any) => sum + a.total, 0);
    const present = this.studentDetail.attendance.reduce(
      (sum: number, a: any) => sum + a.present, 0);
    return total ? Math.round(present / total * 100) : 0;
  }
}