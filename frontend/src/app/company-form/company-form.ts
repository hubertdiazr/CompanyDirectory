import { Component, inject, output, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Company } from '../company';
import { CompanyService } from '../company.service';

type Field = 'name' | 'websiteUrl';

// Same texts as the API (spec 000), so the user sees one message per rule wherever it is checked.
const messages = {
  nameRequired: 'Company name is required.',
  nameMinLength: 'Company name must be at least 3 characters long.',
  urlRequired: 'Website URL is required.',
  urlInvalid:
    'Website URL must be a valid absolute URL starting with http:// or https:// (e.g., https://www.example.com).',
  general: 'Could not register the company. Please try again.',
};

/** Same rule as the API's [HttpUrl]: an absolute URL with http or https. Empty values are left to Validators.required. */
export function httpUrlValidator(control: AbstractControl<string>): ValidationErrors | null {
  const value = control.value;
  if (!value) {
    return null;
  }

  if (URL.canParse(value)) {
    const protocol = new URL(value).protocol;
    if (protocol === 'http:' || protocol === 'https:') {
      return null;
    }
  }

  return { httpUrl: true };
}

/** Registration form: validates the format in the browser and shows the API's errors under each field. */
@Component({
  selector: 'app-company-form',
  imports: [ReactiveFormsModule],
  templateUrl: './company-form.html',
  styleUrl: './company-form.css',
})
export class CompanyForm {
  private readonly companyService = inject(CompanyService);

  readonly created = output<Company>();

  protected readonly form = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(3)],
    }),
    websiteUrl: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, httpUrlValidator],
    }),
  });

  protected readonly saving = signal(false);
  protected readonly successMessage = signal('');
  protected readonly errorMessage = signal('');

  /** On leaving the URL field: "acme.com" becomes "https://acme.com" (visible to the user). */
  protected addHttpsIfMissing(): void {
    const control = this.form.controls.websiteUrl;
    const value = control.value.trim();
    if (value && !value.includes('://')) {
      control.setValue(`https://${value}`);
    }
  }

  /** The message to show under a field, or an empty string if there is nothing to show yet. */
  protected errorFor(field: Field): string {
    const control = this.form.controls[field];
    const errors = control.errors;
    if (!control.touched || !errors) {
      return '';
    }

    if (errors['api']) {
      return errors['api'];
    }
    if (errors['required']) {
      return field === 'name' ? messages.nameRequired : messages.urlRequired;
    }
    if (errors['minlength']) {
      return messages.nameMinLength;
    }
    if (errors['httpUrl']) {
      return messages.urlInvalid;
    }
    return '';
  }

  protected submit(): void {
    this.successMessage.set('');
    this.errorMessage.set('');

    if (this.form.invalid) {
      // Shows the messages of the fields the user has not touched yet.
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    this.companyService.create(this.form.getRawValue()).subscribe({
      next: (company) => {
        this.saving.set(false);
        this.successMessage.set(`Company '${company.name}' was registered.`);
        this.form.reset();
        this.created.emit(company);
      },
      error: (error: HttpErrorResponse) => {
        this.saving.set(false);
        this.showApiErrors(error);
      },
    });
  }

  /** A 400 from the API carries messages per field (errors.name, errors.websiteUrl); anything else gets a general message. */
  private showApiErrors(error: HttpErrorResponse): void {
    const apiErrors: Record<string, string[]> | undefined =
      error.status === 400 ? error.error?.errors : undefined;

    let shown = false;
    for (const field of ['name', 'websiteUrl'] as const) {
      const fieldMessages = apiErrors?.[field];
      if (fieldMessages?.length) {
        this.form.controls[field].setErrors({ api: fieldMessages[0] });
        this.form.controls[field].markAsTouched();
        shown = true;
      }
    }

    if (!shown) {
      this.errorMessage.set(messages.general);
    }
  }
}
