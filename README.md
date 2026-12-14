# Company Directory

A small application to register companies and search them by relevance.

- **Backend:** ASP.NET Core Web API (.NET 9), with an in-memory data store.
- **Frontend:** Angular 22.

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download) (a newer SDK also works).
- [Node.js](https://nodejs.org/) with npm (tested with Node.js 22.23 and npm 10.9).

## Project structure

```
backend/
  CompanyDirectory.sln
  src/CompanyDirectory.Api/          Web API (controllers, services, repository)
  tests/CompanyDirectory.Api.Tests/  xUnit tests (unit and API behavior)
frontend/                            Angular application
```

## Running the backend

```
cd backend/src/CompanyDirectory.Api
dotnet run
```

The API listens on `https://localhost:7000`. Requests to `http://localhost:5000` are redirected to HTTPS.

### HTTPS development certificate

The browser must trust the ASP.NET Core development certificate. Run this once:

```
dotnet dev-certs https --trust
```

If the certificate is not trusted, the API still runs, but the browser blocks the frontend's requests: the page shows *"Could not load the companies. Please make sure the API is running."* even though the API is running. Opening `https://localhost:7000/api/companies` directly in the browser shows a *"Your connection is not private"* warning.

If the browser still reports the connection as not private, remove the old certificates and create a new one, then restart the API and the browser:

```
dotnet dev-certs https --clean
dotnet dev-certs https --trust
```

This only affects the browser. Postman and curl can call the API without trusting the certificate (for example, `curl -k https://localhost:7000/api/companies`). On Linux, `--trust` depends on the distribution; see the [ASP.NET Core documentation](https://learn.microsoft.com/aspnet/core/security/enforcing-ssl#trust-the-aspnet-core-https-development-certificate).

## Running the frontend

With the API running, in another terminal:

```
cd frontend
npm install
npm start
```

Open `http://localhost:4200`. The API only accepts browser requests from this origin (CORS, Development environment).

## Sample data

Data is kept in memory, so it is lost every time the API restarts. To load 10 sample companies, open `backend/src/CompanyDirectory.Api/SampleData.http` in Visual Studio, or in VS Code with the REST Client extension, and send each request.

`CompanyDirectory.Api.http`, in the same folder, has example requests for every success and error case.

## API endpoints

| Method | Route | Responses |
|---|---|---|
| `POST` | `/api/companies` | `201 Created` with the company and a `Location` header; `400 Bad Request` if the data is invalid or the name does not match the website domain |
| `GET` | `/api/companies?search={term}` | `200 OK` with the matching companies (an empty list if none match) |
| `GET` | `/api/companies/{id}` | `200 OK` with the company; `404 Not Found` if it does not exist; `400 Bad Request` if the id is not a number |

**Validation.** The name is required and must have at least 3 characters. The website URL must be an absolute `http://` or `https://` URL. The company name must match the website domain. The domain's main label (`contoso` in `https://www.contoso.com`, `bbc` in `https://www.bbc.co.uk`) must equal one word of the name, or several consecutive words joined, ignoring case and punctuation. For example, `The Walt Disney Company` matches `https://disney.com` and `Coca-Cola` matches `https://www.coca-cola.com`. The domain cannot add words that are not in the name, so `mywall` with `https://www.mywall-company.com` is rejected. This is a deliberate trade-off: it avoids accepting unrelated domains that merely contain the name.

**Search.** `search` is optional. Without it, all companies are returned in alphabetical order. With it, companies match by full or partial name, or by website domain (`contoso.com`, `www.contoso.com` or `https://www.contoso.com/`). Results are ordered by relevance: exact name, then name starting with the term, then name containing it, then domain match. Ties are ordered alphabetically.

**Errors** use the standard ProblemDetails format (`application/problem+json`).

Example request:

```
POST https://localhost:7000/api/companies
Content-Type: application/json

{
  "name": "Contoso",
  "websiteUrl": "https://www.contoso.com"
}
```

Response `201 Created`, with `Location: https://localhost:7000/api/companies/1`:

```json
{
  "id": 1,
  "name": "Contoso",
  "websiteUrl": "https://www.contoso.com"
}
```

Validation error, `400 Bad Request`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "websiteUrl": [
      "The company name 'Contoso' does not match the website domain 'example.com'."
    ]
  }
}
```

## Running the tests

Backend (from `backend/`):

```
dotnet test
```

Frontend (from `frontend/`):

```
npx ng test --watch=false
```
