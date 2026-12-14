import { Component, input, output, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Company } from '../company';

/** Shows the companies it receives and reports search requests; the parent loads the data. */
@Component({
  selector: 'app-company-list',
  imports: [ReactiveFormsModule],
  templateUrl: './company-list.html',
  styleUrl: './company-list.css',
})
export class CompanyList {
  readonly companies = input.required<Company[]>();
  readonly searchChange = output<string>();

  protected readonly searchForm = new FormGroup({
    term: new FormControl('', { nonNullable: true }),
  });

  /** Last term searched; used to choose the empty-list message. */
  protected readonly activeSearch = signal('');

  protected search(): void {
    const term = this.searchForm.controls.term.value.trim();
    this.activeSearch.set(term);
    this.searchChange.emit(term);
  }

  protected clear(): void {
    this.searchForm.reset();
    this.search();
  }
}
