# Azure Services for the Railpen Pension Portal

## Hosting & Compute

### Azure App Service
The MVC application can be deployed directly to an Azure App Service (Windows or Linux plan).
App Service provides managed hosting, auto-scaling, deployment slots (staging/production),
and built-in CI/CD integration with GitHub Actions or Azure DevOps pipelines.

## Data Storage

### Azure SQL Database
The current in-memory EF Core provider is appropriate for development and demonstration, but a
production deployment would replace it with **Azure SQL Database**. This is a fully managed
relational database (PaaS) that supports the same EF Core migrations workflow. The connection
string would be pulled from Azure Key Vault (see below) at runtime.

### Azure Cosmos DB (optional)
If the data model needed to scale horizontally or store unstructured member event history
(e.g. audit trails of fund reassignments), Cosmos DB with its NoSQL document model could
complement or replace the relational store for those scenarios.

## Security & Configuration

### Azure Key Vault
Connection strings, API keys, and any secrets should never be stored in `appsettings.json`
or environment variables directly on the host. **Azure Key Vault** stores these values and the
application retrieves them at startup via the .NET `Azure.Extensions.AspNetCore.Configuration.Secrets`
package — with no code changes required beyond configuration.

### Azure Active Directory (Entra ID)
Pension data is sensitive. **Azure AD / Entra ID** can be integrated with ASP.NET Core's
built-in OpenID Connect middleware to enforce authentication. Role-based access control (RBAC)
could distinguish between read-only advisers and administrators who may reassign funds.

## Observability

### Azure Application Insights
Application Insights provides distributed tracing, request/dependency telemetry, exception
logging, and custom metrics. The .NET SDK integration is a single NuGet package
(`Microsoft.ApplicationInsights.AspNetCore`) with one line in `Program.cs`:
`builder.Services.AddApplicationInsightsTelemetry()`.

### Azure Monitor / Log Analytics
Application Insights feeds into Log Analytics workspaces, enabling long-term retention,
alerting (e.g. spike in failed reassignment requests), and dashboards in Azure Monitor.

## Performance & Delivery

### Azure Front Door / Azure CDN
Static assets (Bootstrap, JavaScript) served from the MVC application can be offloaded
to **Azure CDN** or **Azure Front Door** to reduce latency for geographically distributed users
and reduce load on the App Service instance.

### Azure Cache for Redis
If member or fund data is read far more than it is written, a Redis cache layer (via
`Microsoft.Extensions.Caching.StackExchangeRedis`) could dramatically reduce database
round-trips on the `Members/Index` page.

## CI/CD & DevOps

### Azure DevOps / GitHub Actions
Pipelines can automate build, unit test, and deployment to App Service deployment slots,
allowing blue/green deployments with slot swap for zero-downtime releases.

### Azure Container Registry + Azure Kubernetes Service (AKS)
For larger-scale deployments, the application can be containerised (Dockerfile included
or generated via `dotnet publish`), stored in **Azure Container Registry**, and orchestrated
by **AKS** — providing fine-grained horizontal pod autoscaling and rolling updates.
