/** A company as returned by the API (CompanyResponse). */
export interface Company {
  id: number;
  name: string;
  websiteUrl: string;
}

/** Body sent to POST /api/companies (CreateCompanyRequest). */
export interface CreateCompanyRequest {
  name: string;
  websiteUrl: string;
}
