import { Component, Input, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router, RouterLinkActive } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';
import { AuthService } from '../../../core/services/auth.service';

@Component({
    selector: 'app-dashboard-layout',
    standalone: true,
    imports: [
        CommonModule, RouterModule,
        MatIconModule, MatButtonModule, MatTooltipModule
    ],
    template: `
    <div class="layout-wrapper">
      <aside class="sidebar" [class.collapsed]="collapsed">

        <div class="sidebar-header">
          <div class="logo">
            <div class="logo-icon">AU</div>
            @if (!collapsed) {
              <div class="logo-text">
                <span class="logo-title">E-Leave Pass</span>
                <span class="logo-sub">Telungana University</span>
              </div>
            }
          </div>
          <button mat-icon-button class="collapse-btn"
            (click)="collapsed = !collapsed">
            <mat-icon>{{ collapsed ? 'chevron_right' : 'chevron_left' }}</mat-icon>
          </button>
        </div>

        <!-- User profile with role icon -->
        <div class="user-section">
          <div class="role-avatar" [class]="'role-' + getRoleLower()">
            <mat-icon>{{ getRoleIcon() }}</mat-icon>
          </div>
          @if (!collapsed) {
            <div class="user-info">
              <div class="user-name">{{ user?.name }}</div>
              <div class="user-role-badge" [class]="'role-badge-' + getRoleLower()">
                {{ user?.role }}
              </div>
            </div>
          }
        </div>

        <!-- Nav links -->
        <nav class="nav">
          @for (item of navItems; track item.label) {
            <a class="nav-item"
              [routerLink]="item.path"
              routerLinkActive="active"
              [routerLinkActiveOptions]="{exact: true}"
              [matTooltip]="collapsed ? item.label : ''"
              matTooltipPosition="right">
              <mat-icon>{{ item.icon }}</mat-icon>
              @if (!collapsed) {
                <span>{{ item.label }}</span>
              }
            </a>
          }
        </nav>

        <div class="sidebar-footer">
          <button class="nav-item logout" (click)="logout()"
            [matTooltip]="collapsed ? 'Logout' : ''"
            matTooltipPosition="right">
            <mat-icon>logout</mat-icon>
            @if (!collapsed) { <span>Logout</span> }
          </button>
        </div>

      </aside>

      <div class="main-area">
        <header class="topbar">
          <div class="topbar-left">
            <h2 class="page-title">{{ pageTitle }}</h2>
          </div>
          <div class="topbar-right">
            <span class="dept-badge">
              {{ user?.department || 'Telungana University' }}
            </span>
          </div>
        </header>
        <main class="content">
          <ng-content></ng-content>
        </main>
      </div>
    </div>
  `,
    styles: [`
    .layout-wrapper {
      display: flex;
      height: 100vh;
      overflow: hidden;
      background: #f8f9fc;
    }

    /* Sidebar */
    .sidebar {
      width: 240px;
      background: #0b1437;
      display: flex;
      flex-direction: column;
      transition: width 0.25s ease;
      flex-shrink: 0;
      overflow: hidden;
    }
    .sidebar.collapsed { width: 68px; }

    /* Header */
    .sidebar-header {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 16px 12px;
      border-bottom: 1px solid rgba(255,255,255,0.08);
      min-height: 64px;
    }
    .logo { display: flex; align-items: center; gap: 10px; overflow: hidden; }
    .logo-icon {
      width: 36px; height: 36px; border-radius: 10px;
      background: rgba(255,255,255,0.15);
      display: flex; align-items: center; justify-content: center;
      font-family: 'Poppins', sans-serif;
      font-size: 12px; font-weight: 700; color: white; flex-shrink: 0;
    }
    .logo-title {
      font-family: 'Poppins', sans-serif;
      font-size: 13px; font-weight: 600; color: white;
      white-space: nowrap; display: block;
    }
    .logo-sub {
      font-family: 'Inter', sans-serif;
      font-size: 10px; color: rgba(255,255,255,0.4);
      white-space: nowrap; display: block;
    }
    .collapse-btn {
      color: rgba(255,255,255,0.5) !important;
      width: 28px !important; height: 28px !important; flex-shrink: 0;
    }

    /* User section */
    .user-section {
      display: flex; align-items: center; gap: 10px;
      padding: 16px; border-bottom: 1px solid rgba(255,255,255,0.08);
    }
    .role-avatar {
      width: 40px; height: 40px; border-radius: 12px;
      display: flex; align-items: center; justify-content: center;
      flex-shrink: 0;
    }
    .role-avatar mat-icon { font-size: 22px; width: 22px; height: 22px; }
    .role-student  { background: rgba(109,40,217,0.25); color: #c4b5fd; }
    .role-faculty  { background: rgba(21,128,61,0.25);  color: #86efac; }
    .role-hod      { background: rgba(217,119,6,0.25);  color: #fcd34d; }
    .role-admin    { background: rgba(37,99,235,0.25);  color: #93c5fd; }
    .user-info { overflow: hidden; }
    .user-name {
      font-family: 'Inter', sans-serif; font-size: 13px; font-weight: 500;
      color: white; white-space: nowrap; overflow: hidden; text-overflow: ellipsis;
    }
    .user-role-badge {
      font-family: 'Inter', sans-serif; font-size: 10px; font-weight: 600;
      padding: 2px 8px; border-radius: 10px; margin-top: 3px;
      display: inline-block; text-transform: uppercase; letter-spacing: 0.04em;
    }
    .role-badge-student { background: rgba(109,40,217,0.3); color: #c4b5fd; }
    .role-badge-faculty { background: rgba(21,128,61,0.3);  color: #86efac; }
    .role-badge-hod     { background: rgba(217,119,6,0.3);  color: #fcd34d; }
    .role-badge-admin   { background: rgba(37,99,235,0.3);  color: #93c5fd; }

    /* Nav */
    .nav {
      flex: 1; padding: 12px 8px;
      display: flex; flex-direction: column; gap: 2px; overflow-y: auto;
    }
    .nav-item {
      display: flex; align-items: center; gap: 12px;
      padding: 10px 12px; border-radius: 10px;
      color: rgba(255,255,255,0.55);
      font-family: 'Inter', sans-serif; font-size: 13px; font-weight: 400;
      text-decoration: none; cursor: pointer; border: none;
      background: transparent; width: 100%;
      transition: all 0.15s; white-space: nowrap;
    }
    .nav-item mat-icon {
      font-size: 20px; width: 20px; height: 20px; flex-shrink: 0;
    }
    .nav-item:hover { background: rgba(255,255,255,0.08); color: white; }
    .nav-item.active {
      background: rgba(255,255,255,0.15); color: white; font-weight: 500;
    }
    .nav-item.logout { color: rgba(255,120,120,0.7); }
    .nav-item.logout:hover {
      background: rgba(220,38,38,0.15); color: #fca5a5;
    }

    /* Footer */
    .sidebar-footer {
      padding: 8px; border-top: 1px solid rgba(255,255,255,0.08);
    }

    /* Main */
    .main-area { flex: 1; display: flex; flex-direction: column; overflow: hidden; }
    .topbar {
      height: 64px; background: white;
      border-bottom: 1px solid #e2e8f0;
      display: flex; align-items: center;
      justify-content: space-between; padding: 0 24px; flex-shrink: 0;
    }
    .page-title {
      font-family: 'Poppins', sans-serif;
      font-size: 18px; font-weight: 600; color: #0b1437;
    }
    .dept-badge {
      font-family: 'Inter', sans-serif; font-size: 12px; font-weight: 500;
      background: rgba(11,20,55,0.06); color: #0b1437;
      padding: 5px 14px; border-radius: 20px;
    }
    .content { flex: 1; overflow-y: auto; padding: 24px; }

    @media (max-width: 768px) {
      .sidebar { display: none; }
    }
  `]
})
export class DashboardLayoutComponent implements OnInit {
    @Input() pageTitle = 'Dashboard';
    @Input() navItems: { label: string; icon: string; path: string }[] = [];
    collapsed = false;

    constructor(private auth: AuthService, private router: Router) { }

    ngOnInit(): void { }

    get user() { return this.auth.getUser(); }

    getRoleLower(): string {
        return (this.user?.role || 'student').toLowerCase();
    }

    getRoleIcon(): string {
        const role = this.getRoleLower();
        if (role === 'student') return 'school';
        if (role === 'faculty') return 'person';
        if (role === 'hod') return 'manage_accounts';
        if (role === 'admin') return 'admin_panel_settings';
        return 'person';
    }

    logout(): void { this.auth.logout(); }
}