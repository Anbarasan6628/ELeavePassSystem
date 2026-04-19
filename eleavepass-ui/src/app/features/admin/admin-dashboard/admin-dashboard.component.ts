import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { DashboardLayoutComponent } from '../../../shared/components/dashboard/dashboard-layout.component';
import { StudentService } from '../../../core/services/student.service';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, FormsModule,
    MatButtonModule, MatIconModule, MatInputModule,
    MatSelectModule, MatProgressSpinnerModule,
    MatTooltipModule, DashboardLayoutComponent
  ],
  templateUrl: './admin-dashboard.component.html',
  styleUrl: './admin-dashboard.component.scss'
})
export class AdminDashboardComponent implements OnInit {
  navItems = [
    { label: 'Overview', icon: 'dashboard', path: '/admin' },
    { label: 'Students', icon: 'people', path: '/admin/students' },
  ];

  // View state
  activeView: 'overview' | 'students' | 'add-student' = 'overview';

  // Data
  allStudents: any[] = [];
  filteredStudents: any[] = [];
  facultyList: any[] = [];
  hodList: any[] = [];
  hierarchy: any[] = [];

  // Filters
  searchQuery = '';
  selectedDeptId: number | null = null;

  // Loading states
  isLoading = false;
  submitLoading = false;
  successMsg = '';
  errorMsg = '';

  // Edit mode
  editingStudent: any = null;

  studentForm!: FormGroup;

  departments = [
    { id: 1, name: 'Computer Science (CSE)' },
    { id: 2, name: 'Electronics (ECE)' },
    { id: 3, name: 'Mechanical (MECH)' }
  ];

  years = [1, 2, 3, 4];

  private api = 'https://localhost:44347/api';

  constructor(
    private fb: FormBuilder,
    private studentService: StudentService,
    private http: HttpClient
  ) {
    this.initForm();
  }

  initForm(data?: any): void {
    this.studentForm = this.fb.group({
      name: [data?.name || '', Validators.required],
      email: [data?.email || '', [Validators.required, Validators.email]],
      password: [data ? '' : '', data ? [] : [Validators.required, Validators.minLength(6)]],
      rollNumber: [data?.rollNumber || '', [Validators.required, Validators.pattern('^[A-Z0-9]+$')]],
      year: [data?.year || '', Validators.required],
      departmentId: [data?.departmentId || '', Validators.required],
      facultyId: [data?.facultyId || null],
      guardianName: [data?.guardianName || '', Validators.required],
      guardianEmail: [data?.guardianEmail || '', [Validators.required, Validators.email]],
      guardianPhone: [data?.guardianPhone || '', [Validators.required, Validators.pattern('^[0-9]{10}$')]]
    });
  }

  ngOnInit(): void {
    this.loadAll();
  }

  loadAll(): void {
    this.isLoading = true;
    this.studentService.getAll().subscribe({
      next: (data) => {
        this.allStudents = data;
        this.filteredStudents = data;
        this.isLoading = false;
        this.buildHierarchy();
      },
      error: () => { this.isLoading = false; }
    });
    this.studentService.getFacultyList().subscribe({
      next: (data) => { this.facultyList = data; }
    });
    this.http.get<any[]>(`${this.api}/student/hod-list`).subscribe({
      next: (data) => { this.hodList = data; }
    });
  }

  buildHierarchy(): void {
    this.hierarchy = this.departments.map(dept => ({
      ...dept,
      hod: this.hodList.find(h => h.departmentId === dept.id),
      faculties: this.facultyList
        .filter(f => f.departmentId === dept.id)
        .map(fac => ({
          ...fac,
          students: this.allStudents.filter(s => s.facultyId === fac.id)
        }))
    }));
  }

  filterStudents(): void {
    let list = this.allStudents;
    if (this.selectedDeptId) {
      list = list.filter(s => s.departmentId === this.selectedDeptId);
    }
    if (this.searchQuery.trim()) {
      const q = this.searchQuery.toLowerCase();
      list = list.filter(s =>
        s.name.toLowerCase().includes(q) ||
        s.rollNumber.toLowerCase().includes(q) ||
        s.email.toLowerCase().includes(q)
      );
    }
    this.filteredStudents = list;
  }

  onDeptFilter(deptId: number | null): void {
    this.selectedDeptId = deptId;
    this.filterStudents();
  }

  onSearch(): void {
    this.filterStudents();
  }

  get facultiesByDept(): any[] {
    if (!this.selectedDeptId) return this.facultyList;
    return this.facultyList.filter(f => f.departmentId === this.selectedDeptId);
  }

  get hodByDept(): any {
    if (!this.selectedDeptId) return null;
    return this.hodList.find(h => h.departmentId === this.selectedDeptId);
  }

  openAddStudent(): void {
    this.editingStudent = null;
    this.initForm();
    this.activeView = 'add-student';
    this.errorMsg = '';
  }

  openEditStudent(student: any): void {
    this.editingStudent = student;
    this.initForm(student);
    this.activeView = 'add-student';
    this.errorMsg = '';
  }

  submitStudent(): void {
    if (this.studentForm.invalid) return;
    this.submitLoading = true;
    this.errorMsg = '';

    const obs = this.editingStudent
      ? this.http.put(`${this.api}/student/${this.editingStudent.id}`, this.studentForm.value)
      : this.studentService.create(this.studentForm.value);

    obs.subscribe({
      next: () => {
        this.submitLoading = false;
        this.successMsg = this.editingStudent
          ? 'Student updated successfully!'
          : 'Student created successfully!';
        this.activeView = 'students';
        this.initForm();
        this.editingStudent = null;
        this.loadAll();
        setTimeout(() => this.successMsg = '', 3000);
      },
      error: (err) => {
        this.submitLoading = false;
        this.errorMsg = err.error?.message || 'Failed to save student';
      }
    });
  }

  deleteStudent(id: number): void {
    if (!confirm('Delete this student?')) return;
    this.studentService.delete(id).subscribe({
      next: () => this.loadAll()
    });
  }

  onRollInput(e: any): void {
    e.target.value = e.target.value.toUpperCase().replace(/[^A-Z0-9]/g, '');
    this.studentForm.get('rollNumber')?.setValue(e.target.value);
  }

  onPhoneInput(e: any): void {
    e.target.value = e.target.value.replace(/[^0-9]/g, '');
    this.studentForm.get('guardianPhone')?.setValue(e.target.value);
  }

  getDeptName(id: number): string {
    return this.departments.find(d => d.id === id)?.name || '—';
  }

  get totalStudents() { return this.allStudents.length; }
  get totalFaculty() { return this.facultyList.length; }
  get totalHOD() { return this.hodList.length; }
}