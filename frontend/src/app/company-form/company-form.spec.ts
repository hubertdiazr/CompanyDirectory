import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { FormControl } from '@angular/forms';
import { environment } from '../../environments/environment';
import { Company } from '../company';
import { CompanyForm, httpUrlValidator } from './company-form';

describe('httpUrlValidator', () => {
  const validate = (value: string) => httpUrlValidator(new FormControl(value, { nonNullable: true }));

  it('accepts absolute http and https URLs', () => {
    expect(validate('https://www.example.com')).toBeNull();
    expect(validate('http://acme.com')).toBeNull();
  });

  it('rejects other schemes and values that are not absolute URLs', () => {
    expect(validate('ftp://acme.com')).toEqual({ httpUrl: true });
    expect(validate('acme.com')).toEqual({ httpUrl: true });
    expect(validate('not a url')).toEqual({ httpUrl: true });
  });

  it('leaves an empty value to Validators.required', () => {
    expect(validate('')).toBeNull();
  });
});

describe('CompanyForm', () => {
  const url = `${environment.apiUrl}/api/companies`;
  let fixture: ComponentFixture<CompanyForm>;
  let element: HTMLElement;
  let httpTesting: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CompanyForm],
      // The testing backend captures the POST instead of sending it, so no real API is needed.
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(CompanyForm);
    element = fixture.nativeElement as HTMLElement;
    httpTesting = TestBed.inject(HttpTestingController);
    await fixture.whenStable();
  });

  afterEach(() => httpTesting.verify());

  // Helpers that act like a user: type into a field, leave it, and press the submit button.
  function type(id: string, value: string): void {
    const input = element.querySelector<HTMLInputElement>(`#${id}`)!;
    input.value = value;
    input.dispatchEvent(new Event('input'));
  }

  function leave(id: string): void {
    element.querySelector<HTMLInputElement>(`#${id}`)!.dispatchEvent(new Event('blur'));
  }

  async function submit(): Promise<void> {
    element.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();
    await render();
  }

  async function render(): Promise<void> {
    fixture.detectChanges();
    await fixture.whenStable();
  }

  const text = () => element.textContent ?? '';

  it('does not send an empty form and shows the required messages', async () => {
    await submit();

    httpTesting.expectNone(url);
    expect(text()).toContain('Company name is required.');
    expect(text()).toContain('Website URL is required.');
  });

  it('shows the format messages for a short name and an invalid URL', async () => {
    type('name', 'Ac');
    type('websiteUrl', 'ftp://acme.com');
    await submit();

    httpTesting.expectNone(url);
    expect(text()).toContain('Company name must be at least 3 characters long.');
    expect(text()).toContain('Website URL must be a valid absolute URL');
  });

  it('adds https:// when leaving the URL field without a scheme', async () => {
    type('websiteUrl', 'acme.com');
    leave('websiteUrl');
    await render();

    expect(element.querySelector<HTMLInputElement>('#websiteUrl')!.value).toBe('https://acme.com');
  });

  it('registers a valid company, shows the success message, clears the form and emits created', async () => {
    let created: Company | undefined;
    fixture.componentInstance.created.subscribe((company) => (created = company));

    type('name', 'Acme');
    type('websiteUrl', 'https://www.acme.com');
    await submit();

    const request = httpTesting.expectOne(url);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ name: 'Acme', websiteUrl: 'https://www.acme.com' });
    request.flush({ id: 1, name: 'Acme', websiteUrl: 'https://www.acme.com' }, { status: 201, statusText: 'Created' });
    await render();

    expect(text()).toContain("Company 'Acme' was registered.");
    expect(element.querySelector<HTMLInputElement>('#name')!.value).toBe('');
    expect(created).toEqual({ id: 1, name: 'Acme', websiteUrl: 'https://www.acme.com' });
  });

  it('shows a 400 error from the API under its field', async () => {
    type('name', 'Acme');
    type('websiteUrl', 'https://www.example.com');
    await submit();

    const relevanceError = "The company name 'Acme' does not match the website domain 'example.com'.";
    httpTesting
      .expectOne(url)
      .flush({ status: 400, errors: { websiteUrl: [relevanceError] } }, { status: 400, statusText: 'Bad Request' });
    await render();

    expect(text()).toContain(relevanceError);
  });

  it('shows a general message when the API cannot be reached', async () => {
    type('name', 'Acme');
    type('websiteUrl', 'https://www.acme.com');
    await submit();

    httpTesting.expectOne(url).error(new ProgressEvent('error'));
    await render();

    expect(text()).toContain('Could not register the company. Please try again.');
  });
});
