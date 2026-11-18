import { Component, HostListener, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { BackendInfo, Katze, KatzeEingabe, KatzenService } from './katzen.service';

interface Glitzer { id: number; x: number; y: number; zeichen: string; }
interface Herz { id: number; x: number; y: number; dx: number; dy: number; zeichen: string; }

const FLUG_KATZEN = ['🐱', '😻', '🐈', '😸', '🐈‍⬛', '😽', '🙀', '😹', '🦄', '🌈', '💖', '🐾'];
const GLITZER = ['✨', '💖', '⭐', '💕', '🌟', '💗', '🎀'];
const HERZEN = ['💖', '💕', '💗', '💓', '💞', '😻', '✨', '🌸'];

function leereEingabe(): KatzeEingabe {
  return { name: '', rasse: '', fellfarbe: '', geburtsdatum: null, lieblingsleckerli: '', kuschelfaktor: 10 };
}

@Component({
  imports: [FormsModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnInit {
  private readonly service = inject(KatzenService);
  private naechsteId = 0;

  protected readonly katzen = signal<Katze[]>([]);
  protected readonly laedt = signal(true);
  protected readonly fehler = signal<string | null>(null);
  protected readonly info = signal<BackendInfo | null>(null);
  protected readonly glitzer = signal<Glitzer[]>([]);
  protected readonly herzen = signal<Herz[]>([]);
  protected readonly bearbeiteId = signal<number | null>(null);
  protected eingabe: KatzeEingabe = leereEingabe();

  protected readonly flugKatzen = Array.from({ length: 18 }, (_, i) => ({
    zeichen: FLUG_KATZEN[i % FLUG_KATZEN.length],
    top: Math.round(Math.random() * 90),
    dauer: 6 + Math.round(Math.random() * 12),
    verzoegerung: -Math.round(Math.random() * 15),
    groesse: 1.5 + Math.random() * 3,
    rueckwaerts: i % 3 === 0,
  }));

  async ngOnInit(): Promise<void> {
    await this.laden();
  }

  protected async laden(): Promise<void> {
    this.laedt.set(true);
    try {
      this.katzen.set(await this.service.alle());
      this.info.set(await this.service.info());
      this.fehler.set(null);
    } catch {
      this.fehler.set('Die Kätzchen erreichen das Backend nicht!');
    } finally {
      this.laedt.set(false);
    }
  }

  protected herzchen(anzahl: number): string {
    return '💖'.repeat(anzahl) + '🤍'.repeat(10 - anzahl);
  }

  protected alter(katze: Katze): string {
    if (!katze.geburtsdatum) return 'ein Mysterium 🔮';
    const jahre = Math.floor((Date.now() - new Date(katze.geburtsdatum).getTime()) / (365.25 * 24 * 3600 * 1000));
    return `${jahre} ${jahre === 1 ? 'Jahr' : 'Jahre'} (${jahre * 5 + 15} in Katzenjahren 🤯)`;
  }

  protected async streicheln(katze: Katze, event: MouseEvent): Promise<void> {
    this.konfetti(event.clientX, event.clientY);
    try {
      const neu = await this.service.streicheln(katze.id);
      this.katzen.update(liste => liste.map(k => (k.id === neu.id ? neu : k)));
    } catch {
      this.fehler.set('Streicheln fehlgeschlagen! Das Backend hat keine Lust. 😾');
    }
  }

  protected bearbeiten(katze: Katze): void {
    this.bearbeiteId.set(katze.id);
    this.eingabe = {
      name: katze.name,
      rasse: katze.rasse,
      fellfarbe: katze.fellfarbe,
      geburtsdatum: katze.geburtsdatum,
      lieblingsleckerli: katze.lieblingsleckerli,
      kuschelfaktor: katze.kuschelfaktor,
    };
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  protected abbrechen(): void {
    this.bearbeiteId.set(null);
    this.eingabe = leereEingabe();
  }

  protected async speichern(event: SubmitEvent): Promise<void> {
    const daten: KatzeEingabe = { ...this.eingabe, geburtsdatum: this.eingabe.geburtsdatum || null };
    try {
      const id = this.bearbeiteId();
      if (id === null) {
        const neu = await this.service.anlegen(daten);
        this.katzen.update(liste => [...liste, neu]);
      } else {
        const neu = await this.service.aendern(id, daten);
        this.katzen.update(liste => liste.map(k => (k.id === neu.id ? neu : k)));
      }
      this.konfetti(window.innerWidth / 2, 200);
      this.abbrechen();
      this.fehler.set(null);
    } catch {
      this.fehler.set('Speichern hat nicht geklappt! 😿');
    }
  }

  protected async loeschen(katze: Katze): Promise<void> {
    if (!confirm(`Willst du ${katze.name} wirklich aus dem Katzenparadies verbannen?! 😿😿😿`)) return;
    try {
      await this.service.loeschen(katze.id);
      this.katzen.update(liste => liste.filter(k => k.id !== katze.id));
    } catch {
      this.fehler.set('Löschen fehlgeschlagen! Die Katze weigert sich zu gehen. 😼');
    }
  }

  @HostListener('document:mousemove', ['$event'])
  protected glitzerSpur(event: MouseEvent): void {
    if (Math.random() > 0.45) return;
    const funke: Glitzer = {
      id: this.naechsteId++,
      x: event.clientX + (Math.random() * 20 - 10),
      y: event.clientY + (Math.random() * 20 - 10),
      zeichen: GLITZER[Math.floor(Math.random() * GLITZER.length)],
    };
    this.glitzer.update(liste => [...liste.slice(-40), funke]);
    setTimeout(() => this.glitzer.update(liste => liste.filter(g => g.id !== funke.id)), 1000);
  }

  private konfetti(x: number, y: number): void {
    const neue: Herz[] = Array.from({ length: 24 }, () => {
      const winkel = Math.random() * Math.PI * 2;
      const weite = 80 + Math.random() * 220;
      return {
        id: this.naechsteId++,
        x, y,
        dx: Math.cos(winkel) * weite,
        dy: Math.sin(winkel) * weite - 120,
        zeichen: HERZEN[Math.floor(Math.random() * HERZEN.length)],
      };
    });
    this.herzen.update(liste => [...liste, ...neue]);
    const ids = new Set(neue.map(h => h.id));
    setTimeout(() => this.herzen.update(liste => liste.filter(h => !ids.has(h.id))), 1300);
  }
}
