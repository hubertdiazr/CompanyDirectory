import { Component, inject, OnInit, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { environment } from '../environments/environment';

/**
 * Temporary connection check (spec 005): calls the API on load and shows the result.
 * Spec 006 replaces it with the form and the company list.
 */
@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App implements OnInit {
  private readonly http = inject(HttpClient);

  protected readonly status = signal('Connecting to the API...');

  ngOnInit(): void {
    this.http.get<unknown[]>(`${environment.apiUrl}/api/companies`).subscribe({
      next: (companies) => this.status.set(`Connected — ${companies.length} companies`),
      // Status 0 means the browser blocked or could not send the request (API down, CORS, certificate).
      error: (error: HttpErrorResponse) =>
        this.status.set(`Could not reach the API (status ${error.status}): ${error.message}`),
    });
  }
}
