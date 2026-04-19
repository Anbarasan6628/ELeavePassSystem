import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class GatePassService {
  private api = 'https://localhost:44347/api';

  constructor(private http: HttpClient) {}

  getMyPasses(): Observable<any[]> {
    return this.http.get<any[]>(`${this.api}/gatepass/my`);
  }

  createPass(data: any): Observable<any> {
    return this.http.post(`${this.api}/gatepass`, data);
  }

  getPendingForFaculty(): Observable<any[]> {
    return this.http.get<any[]>(`${this.api}/gatepass/pending`);
  }

  facultyAction(id: number, data: any): Observable<any> {
    return this.http.put(`${this.api}/gatepass/${id}/faculty`, data);
  }

  getPendingForHod(): Observable<any[]> {
    return this.http.get<any[]>(`${this.api}/gatepass/hod-pending`);
  }

  hodAction(id: number, data: any): Observable<any> {
    return this.http.put(`${this.api}/gatepass/${id}/hod`, data);
  }

  getMonthlySummary(year: number, month: number): Observable<any[]> {
    return this.http.get<any[]>(
      `${this.api}/gatepass/monthly-summary?year=${year}&month=${month}`
    );
  }

  getByDate(date: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.api}/gatepass/by-date?date=${date}`);
  }
}