# Northwind Blazor App Developer Documentation

## Overview

Northwind Blazor App is a full-stack CRUD application built with ASP.NET Core, Entity Framework Core, and Blazor Server. It demonstrates best practices for interactive web development, modular architecture, and clean separation between backend and frontend.

---

## Solution Structure

```
NorthwindBlazorApp.sln
├── Northwind.Api/           # ASP.NET Core Web API (data access, business logic)
├── Northwind.BlazorWebApp/  # Blazor Server UI (interactive pages)
├── Northwind.Shared/        # Shared DTOs and models
## High-Level Architecture
```mermaid
graph TD
    A[Blazor WebApp] -- HTTP/JSON --> B[API Controllers]
    B -- EF Core --> C[Database]
    A -- Shared DTOs --> D[Northwind.Shared]
    B -- Shared DTOs --> D
```

- **Blazor WebApp**: Interactive UI, CRUD pages, modals, validation
- **API Controllers**: REST endpoints for each entity (Customers, Categories, etc.)
- **Northwind.Shared**: DTOs for data transfer between frontend and backend
- **Database**: SQL Server (via EF Core)

---

## Page & Component Design

Each entity (Customers, Categories, Employees, Orders, Products, Shippers, Suppliers) has a dedicated Razor page with:
- Table listing all records
- Add/Edit modal (Bootstrap)
- Validation and error handling
- Delete functionality
- Interactive server-side rendering (`@rendermode RenderMode.InteractiveServer`)

### Example: Customers Page

- Uses `CustomerDto` for data
- Loads data via `HttpClient` from `/api/customers`
- All actions refresh the table after completion

---

## Data Flow & API Wiring

```mermaid
sequenceDiagram
    participant UI as Blazor Page
    participant API as API Controller
    participant DB as Database
    UI->>API: GET /api/customers
    API->>DB: Query Customers
    API-->>UI: List<CustomerDto>
    UI->>API: POST /api/customers (new)
    API->>DB: Insert Customer
    API-->>UI: Created CustomerDto
    UI->>API: PUT /api/customers/{id} (edit)
    API->>DB: Update Customer
    API-->>UI: NoContent
    UI->>API: DELETE /api/customers/{id}
    API->>DB: Delete Customer
    API-->>UI: NoContent
```


## Render Modes & Interactivity

- All pages use `@rendermode RenderMode.InteractiveServer` for real-time UI updates and event handling.
- Requires `@using Microsoft.AspNetCore.Components.Web` at the top of each page.

---


- Add/Edit modals use `<DataAnnotationsValidator />` and `<ValidationSummary />`.


- DTOs are defined in `Northwind.Shared` for strong typing and reusability.
- API endpoints follow REST conventions.
- UI logic is separated from data access.
- Bootstrap is used for consistent styling.
- Easily add new entities by following the page/component template.

---

## Developer Workflow

1. Add new DTO to `Northwind.Shared`
2. Implement API controller in `Northwind.Api`
3. Create Razor page in `Northwind.BlazorWebApp`
4. Reference DTO and API endpoint in the page
5. Use modal, validation, and refresh logic as shown in Customers

---

## Diagrams & Charts

- Architecture and data flow diagrams are provided in Mermaid syntax for easy conversion to PNG/PDF/HTML.
- You can use VS Code extensions or online tools to render and export these diagrams.

---

## Exporting to PDF

- Open this Markdown file in VS Code or another Markdown editor
- Use a Markdown-to-PDF extension or tool (e.g., Pandoc, Markdown PDF)
- Alternatively, copy diagrams to Mermaid Live Editor and export as PNG/PDF

---

## Contact & Support

For questions or contributions, contact the project owner or refer to the README for setup instructions.

---

**End of Documentation**
