import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';
import { Company, CreateCompanyRequest } from './company';

/** Calls the companies API. Components use this service instead of HttpClient directly. */
@Injectable({ providedIn: 'root' })
export class CompanyService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/companies`;

  /** All companies alphabetically, or the matches ordered by relevance when a search term is given. */
  getCompanies(search: string): Observable<Company[]> {
    const term = search.trim();
    const params = term ? new HttpParams().set('search', term) : undefined;
    return this.http.get<Company[]>(this.baseUrl, { params });
  }

  create(request: CreateCompanyRequest): Observable<Company> {
    return this.http.post<Company>(this.baseUrl, request);
  }
}
