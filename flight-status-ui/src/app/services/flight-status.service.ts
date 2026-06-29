import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { FlightStatusResult } from '../models/flight-status.model';

@Injectable({ providedIn: 'root' })
export class FlightStatusService {
  private readonly apiBase = 'http://localhost:5000';
  private readonly http = inject(HttpClient);

  getFlightStatus(flightNumber: string, date: string): Observable<FlightStatusResult> {
    const params = new HttpParams()
      .set('flightNumber', flightNumber.trim().toUpperCase())
      .set('date', date);

    return this.http
      .get<FlightStatusResult>(`${this.apiBase}/flights/status`, { params })
      .pipe(catchError(this.handleError));
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    const message =
      error.error?.error ??
      (error.status === 0
        ? 'Cannot reach the API server. Please check it is running.'
        : `Server error ${error.status}: ${error.statusText}`);
    return throwError(() => new Error(message));
  }
}
