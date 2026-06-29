import { Component, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-search-form',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './search-form.html',
  styleUrl: './search-form.scss',
})
export class SearchFormComponent {
  readonly search = output<{ flightNumber: string; date: string }>();

  flightNumber = signal('');
  date = signal('');
  submitted = signal(false);

  get flightNumberValue(): string { return this.flightNumber(); }
  set flightNumberValue(v: string) { this.flightNumber.set(v); }

  get dateValue(): string { return this.date(); }
  set dateValue(v: string) { this.date.set(v); }

  onSubmit(): void {
    this.submitted.set(true);
    if (!this.flightNumber().trim() || !this.date()) return;
    this.search.emit({ flightNumber: this.flightNumber().trim(), date: this.date() });
  }
}
