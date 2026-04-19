import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, tap } from 'rxjs';

export interface User {
    id: number;
    name: string;
    email: string;
    role: string;
    department: string;
    studentId?: number | null;
    rollNumber?: string | null;
}

export interface LoginResponse {
    token: string;
    user: User;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
    private apiUrl = 'https://localhost:44347/api';
    private currentUserSubject = new BehaviorSubject<User | null>(null);
    currentUser$ = this.currentUserSubject.asObservable();

    constructor(private http: HttpClient, private router: Router) {
        try {
            const stored = localStorage.getItem('user');
            if (stored && stored !== 'undefined' && stored !== 'null') {
                this.currentUserSubject.next(JSON.parse(stored));
            }
        } catch (e) {
            console.warn('Failed to parse stored user — clearing localStorage');
            localStorage.removeItem('user');
            localStorage.removeItem('token');
        }
    }

    login(email: string, password: string): Observable<any> {
        return this.http.post<any>(
            `${this.apiUrl}/auth/login`,
            { email, password }
        ).pipe(
            tap(res => {
                console.log('Full API response:', JSON.stringify(res));

                // Handle both { token, user: {...} } and flat { token, name, role... }
                const token = res.token;

                const user: User = res.user
                    ? {
                        id: res.user.id,
                        name: res.user.name,
                        email: res.user.email,
                        role: res.user.role,
                        department: res.user.department ?? 'Telungana University',
                        studentId: res.user.studentId ?? null,
                        rollNumber: res.user.rollNumber ?? null
                    }
                    : {
                        id: res.id,
                        name: res.name,
                        email: res.email,
                        role: res.role,
                        department: res.department ?? 'Telungana University',
                        studentId: res.studentId ?? null,
                        rollNumber: res.rollNumber ?? null
                    };

                console.log('Token:', token);
                console.log('User saved:', user);

                localStorage.setItem('token', token);
                localStorage.setItem('user', JSON.stringify(user));
                this.currentUserSubject.next(user);
            })
        );
    }

    logout(): void {
        localStorage.clear();
        this.currentUserSubject.next(null);
        this.router.navigate(['/login']);
    }

    getToken(): string | null {
        return localStorage.getItem('token');
    }

    getUser(): User | null {
        return this.currentUserSubject.value;
    }

    getRole(): string {
        return this.getUser()?.role ?? '';
    }

    getUserId(): number | null {
        return this.getUser()?.id ?? null;
    }

    getStudentId(): number | null {
        return this.getUser()?.studentId ?? null;
    }

    isLoggedIn(): boolean {
        return !!this.getToken();
    }

    isRole(role: string): boolean {
        return this.getRole().toLowerCase() === role.toLowerCase();
    }
}