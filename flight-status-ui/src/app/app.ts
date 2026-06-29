import { Component, inject, signal } from '@angular/core';
import { FlightStatusService } from './services/flight-status.service';
import { FlightStatusResult } from './models/flight-status.model';
import { SearchFormComponent } from './components/search-form/search-form';
import { StatusCardComponent } from './components/status-card/status-card';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [SearchFormComponent, StatusCardComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  private readonly flightStatusService = inject(FlightStatusService);

  readonly result = signal<FlightStatusResult | null>(null);
  readonly loading = signal(false);
  readonly errorMessage = signal<string | null>(null);

  onSearch(params: { flightNumber: string; date: string }): void {
    this.loading.set(true);
    this.result.set(null);
    this.errorMessage.set(null);

    this.flightStatusService
      .getFlightStatus(params.flightNumber, params.date)
      .subscribe({
        next: (data) => {
          this.result.set(data);
          this.loading.set(false);
        },
        error: (err: Error) => {
          this.errorMessage.set(err.message);
          this.loading.set(false);
        },
      });
  }
}
