# 04 — ASP.NET Core & EF Core

Your daily stack. Polish .NET companies test this hard.

## Web API
- [ ] Request pipeline & middleware (order matters!)
- [ ] Controllers vs Minimal APIs
- [ ] Routing, model binding, validation (DataAnnotations / FluentValidation)
- [ ] Filters (action, exception, authorization)
- [ ] REST: verbs, status codes, idempotency, versioning, pagination
- [ ] Global error handling + ProblemDetails
- [ ] Configuration & Options pattern, environments, secrets
- [ ] Logging (ILogger, Serilog), health checks
- [ ] CORS (needed for your Angular frontends)

## Security
- [ ] Authentication vs authorization
- [ ] JWT (structure, signing, refresh tokens), cookies
- [ ] Policies & roles, ASP.NET Core Identity
- [ ] OWASP basics: SQL injection, XSS, CSRF, secrets in code

## EF Core
- [ ] DbContext lifetime (scoped), change tracking, AsNoTracking
- [ ] Migrations
- [ ] Relationships, Include, N+1 problem, projections with Select
- [ ] Loading: eager / lazy / explicit
- [ ] Transactions, concurrency tokens
- [ ] Raw SQL & when to use Dapper

## Performance
- [ ] Caching: IMemoryCache, distributed cache (Redis), output caching
- [ ] async all the way, CancellationToken
- [ ] Rate limiting, background services (IHostedService)
