export type UnifiedFlightStatus =
  | 'OnTime'
  | 'Delayed'
  | 'Cancelled'
  | 'Diverted'
  | 'Unknown';

export interface FlightStatusResult {
  flightNumber: string;
  date: string;
  status: UnifiedFlightStatus;
  scheduledDeparture: string | null;
  actualDeparture: string | null;
  scheduledArrival: string | null;
  actualArrival: string | null;
  /** AeroTrack only */
  terminal: string | null;
  /** AeroTrack only */
  gate: string | null;
  /** AeroTrack only, when Delayed */
  delayReason: string | null;
  lastUpdatedUtc: string;
  providerName: string;
  message: string | null;
}
