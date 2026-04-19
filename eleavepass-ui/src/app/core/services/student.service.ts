import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class StudentService {
    private api = 'https://localhost:44347/api';

    constructor(private http: HttpClient) { }

    getAll(): Observable<any[]> {
        return this.http.get<any[]>(`${this.api}/student`);
    }

    getById(id: number): Observable<any> {
        return this.http.get<any>(`${this.api}/student/${id}`);
    }

    create(data: any): Observable<any> {
        return this.http.post(`${this.api}/student`, data);
    }

    delete(id: number): Observable<any> {
        return this.http.delete(`${this.api}/student/${id}`);
    }

    getBelowThreshold(): Observable<any[]> {
        return this.http.get<any[]>(`${this.api}/attendance/below-threshold`);
    }
    
    getFacultyList(): Observable<any[]> {
        return this.http.get<any[]>(`${this.api}/student/faculty-list`);
    }
}