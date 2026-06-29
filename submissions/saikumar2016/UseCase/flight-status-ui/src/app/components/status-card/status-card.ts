import { Component, input, computed } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FlightStatusResult, UnifiedFlightStatus } from '../../models/flight-status.model';

@Component({
  selector: 'app-status-card',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './status-card.html',
  styleUrl: './status-card.scss',
})
export class StatusCardComponent {
  readonly result = input.required<FlightStatusResult>();

  readonly statusClass = computed(() => {
    const map: Record<UnifiedFlightStatus, string> = {
      OnTime:    'status--on-time',
      Delayed:   'status--delayed',
      Cancelled: 'status--cancelled',
      Diverted:  'status--diverted',
      Unknown:   'status--unknown',
    };
    return map[this.result().status] ?? 'status--unknown';
  });

  readonly statusLabel = computed(() => {
    const map: Record<UnifiedFlightStatus, string> = {
      OnTime:    'On Time',
      Delayed:   'Delayed',
      Cancelled: 'Cancelled',
      Diverted:  'Diverted',
      Unknown:   'Unknown',
    };
    return map[this.result().status] ?? 'Unknown';
  });
}
