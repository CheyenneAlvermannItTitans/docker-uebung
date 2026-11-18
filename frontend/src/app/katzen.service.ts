import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

/** Hier wohnt das Backend. 🏠🐾 */
export const API_URL = 'http://localhost:5080/api';

export interface Katze {
  id: number;
  name: string;
  rasse: string;
  fellfarbe: string;
  geburtsdatum: string | null;
  lieblingsleckerli: string;
  kuschelfaktor: number;
  streicheleinheiten: number;
}

export interface KatzeEingabe {
  name: string;
  rasse: string;
  fellfarbe: string;
  geburtsdatum: string | null;
  lieblingsleckerli: string;
  kuschelfaktor: number;
}

export interface BackendInfo {
  umgebung: string;
  rechner: string;
  version: string;
}

@Injectable({ providedIn: 'root' })
export class KatzenService {
  private readonly http = inject(HttpClient);

  alle(): Promise<Katze[]> {
    return firstValueFrom(this.http.get<Katze[]>(`${API_URL}/katzen`));
  }

  anlegen(eingabe: KatzeEingabe): Promise<Katze> {
    return firstValueFrom(this.http.post<Katze>(`${API_URL}/katzen`, eingabe));
  }

  aendern(id: number, eingabe: KatzeEingabe): Promise<Katze> {
    return firstValueFrom(this.http.put<Katze>(`${API_URL}/katzen/${id}`, eingabe));
  }

  loeschen(id: number): Promise<unknown> {
    return firstValueFrom(this.http.delete(`${API_URL}/katzen/${id}`));
  }

  streicheln(id: number): Promise<Katze> {
    return firstValueFrom(this.http.post<Katze>(`${API_URL}/katzen/${id}/streicheln`, {}));
  }

  info(): Promise<BackendInfo> {
    return firstValueFrom(this.http.get<BackendInfo>(`${API_URL}/info`));
  }
}
