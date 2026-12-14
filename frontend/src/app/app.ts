import { Component, inject, OnInit, signal } from '@angular/core';
import { Company } from './company';
import { CompanyForm } from './company-form/company-form';
import { CompanyList } from './company-list/company-list';
import { CompanyService } from './company.service';

/** Page container: loads the companies and coordinates the child components. */
@Component({
  selector: 'app-root',
  imports: [CompanyForm, CompanyList],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App implements OnInit {
  private readonly companyService = inject(CompanyService);

  protected readonly companies = signal<Company[]>([]);
  protected readonly loadError = signal('');
  private search = '';

  ngOnInit(): void {
    this.loadCompanies();
  }

  protected onCreated(): void {
    this.loadCompanies();
  }

  protected onSearch(term: string): void {
    this.search = term;
    this.loadCompanies();
  }

  private loadCompanies(): void {
    this.companyService.getCompanies(this.search).subscribe({
      next: (companies) => {
        this.companies.set(companies);
        this.loadError.set('');
      },
      error: () => this.loadError.set('Could not load the companies. Please make sure the API is running.'),
    });
  }
}
