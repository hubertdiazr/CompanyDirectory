import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { environment } from '../environments/environment';
import { Company } from './company';
import { CompanyService } from './company.service';

describe('CompanyService', () => {
  const baseUrl = `${environment.apiUrl}/api/companies`;
  let service: CompanyService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      // The testing backend captures requests instead of sending them, so no real API is needed.
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(CompanyService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    // Fails the test if a request was made that the test did not expect.
    httpTesting.verify();
  });

  it('getCompanies without a search term requests the list without the search parameter', () => {
    const companies: Company[] = [{ id: 1, name: 'Acme', websiteUrl: 'https://acme.com' }];
    let result: Company[] | undefined;

    service.getCompanies('   ').subscribe((response) => (result = response));

    const request = httpTesting.expectOne(baseUrl);
    expect(request.request.method).toBe('GET');
    expect(request.request.params.has('search')).toBe(false);
    request.flush(companies);
    expect(result).toEqual(companies);
  });

  it('getCompanies with a search term sends it as the trimmed search parameter', () => {
    service.getCompanies('  acme  ').subscribe();

    const request = httpTesting.expectOne((req) => req.url === baseUrl);
    expect(request.request.params.get('search')).toBe('acme');
    request.flush([]);
  });

  it('create posts the request body and returns the created company', () => {
    const body = { name: 'Acme', websiteUrl: 'https://acme.com' };
    let result: Company | undefined;

    service.create(body).subscribe((response) => (result = response));

    const request = httpTesting.expectOne(baseUrl);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(body);
    request.flush({ id: 1, ...body });
    expect(result).toEqual({ id: 1, ...body });
  });
});
