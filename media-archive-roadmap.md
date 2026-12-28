# Private Media Archive — Project Roadmap

Baseline and last update: December 28, 2026. Status: README and repository setup; .NET verified.

## Goals and working agreement
- Build a private, self-hosted archive for photographs, videos, music and recordings.
- Deliver an MVP before advanced features. The developer writes the code; assistance is for documentation, examples, design discussion, debugging and review as requested.
- Explain every supplied command, its executable, arguments, flags, purpose and effects; provide examples and documentation as requested rather than implementing features for the developer.
- Prioritize SQL/PostgreSQL and media processing (FFmpeg), alongside .NET and React.
- Use only non-sensitive test data on the Ubuntu development machine; eventual deployment is on home hardware. No public exposure or real archive import until security and recovery checks pass.

## Stack
- C# / .NET 10 LTS / ASP.NET Core Web API
- TypeScript / React / Vite / CSS
- PostgreSQL, SQL, Entity Framework Core (primary ORM), Npgsql EF Core provider
- ASP.NET Core Identity; local filesystem for original media; FFmpeg and ffprobe for derivatives and metadata
- Git, automated tests, Docker Compose later; private networking or HTTPS reverse proxy later

## MVP acceptance criteria
- [ ] Login with private accounts; authorization enforced on every media endpoint.
- [ ] Upload supported test media with validation.
- [ ] Browse a media gallery.
- [ ] View images and play supported audio/video formats.
- [ ] Create albums and associate media with them.
- [ ] Download unchanged original files.

## Milestones
| # | Status | Deliverable | Learning focus |
|---|---|---|---|
| 0 | In progress | Finish repository setup and README; .NET SDK and console test complete | .NET CLI, Ubuntu |
| 1 | Not started | Basic API and frontend gallery using test files | HTTP, C#, React, TypeScript |
| 2 | Not started | Upload/download | Streams, validation, filesystem |
| 3 | Not started | PostgreSQL and EF Core integration | SQL, schemas, constraints, joins, migrations, generated SQL and query plans |
| 4 | Not started | Authentication and authorization | Identity, cookies, access control |
| 5 | Not started | Gallery and albums | React state, relational modeling |
| 6 | Not started | Thumbnails and metadata | FFmpeg, ffprobe, background jobs |
| 7 | Not started | Audio/video playback | Codecs, containers, HTTP range requests |
| 8 | Not started | Search/filtering | SQL, indexes, pagination |
| 9 | Not started | Local home-server deployment | Docker Compose, Linux |
| 10 | Not started | Secure remote access with test data only | TLS, networking, access controls |
| 11 | Not started | Automated backups and restore verification | Integrity, disaster recovery |
| 12 | Not started | Security hardening and production readiness | Authorization tests, configuration, recovery gates |
| 13 | Not started | Isolated public portfolio demo | Deployment isolation, seeding, rate limiting, CI/CD |
| 14 | Deferred | Advanced features | Incremental system design |

**Stage A (0–7):** Functional local MVP with test data.

**Stage B (8–13):** Production readiness, secure private archive and isolated public demo. Explore demo architecture near the end of MVP development. No real personal data or public deployment before security and recovery gates are satisfied.

**Stage C (14 onward):** Advanced functionality.

## Advanced backlog (not MVP requirements)
- [ ] EXIF extraction
- [ ] SHA-256 duplicate detection
- [ ] Drag-and-drop upload
- [ ] Chronological timeline
- [ ] Music playlists
- [ ] Audio waveform visualization
- [ ] Background thumbnail generation and job tracking
- [ ] Family accounts and shared albums
- [ ] Resumable large-file uploads
- [ ] Adaptive bitrate streaming
- [ ] Phone photo synchronization
- [ ] Offline progressive web app
- [ ] Local AI-powered tagging

## Architecture and data
Store original files outside the repository and web root; keep metadata in PostgreSQL. Keep generated previews separate. Candidate entities: users, media, albums, album-media, tags, media-tags, permissions, processing jobs. Consider a storage abstraction when useful; avoid premature microservices.

## SQL and EF Core learning strategy
Use EF Core as the primary persistence abstraction, with its Npgsql provider for PostgreSQL. Learn SQL directly alongside EF Core rather than replacing the ORM.

For database features: define requirements, design the relational schema, write and understand the equivalent SQL, implement with EF Core/LINQ, inspect generated SQL with `ToQueryString()` or logging, and evaluate query plans with PostgreSQL `EXPLAIN` / `EXPLAIN ANALYZE` (the latter executes the statement; take care with mutations).

- High priority: relational theory, normalization (1NF–3NF), keys, cardinality, constraints, joins, indexes (including composite), ACID, transactions, parameterized queries and injection prevention, migrations, query plans and performance.
- Medium priority: CTEs, window functions, views, full-text search, JSONB, MVCC and concurrency.
- Later: stored procedures/functions and partitioning.
- Learn FFmpeg and ffprobe directly at the command line before integrating them into C#.

## Git conventions
The developer is already familiar with Git; focus on commit quality rather than basic operations. Use Conventional Commits: `type(optional scope): imperative description` (omit parentheses when no scope is needed).

| Type | Purpose | Example |
|---|---|---|
| feat | New functionality | `feat(api): add media endpoint` |
| fix | Bug correction | `fix(storage): handle missing files` |
| docs | Documentation | `docs: update project roadmap` |
| refactor | Internal restructuring without intended behavior change | `refactor(api): extract media service` |
| test | Tests | `test(storage): verify file integrity` |
| chore | Maintenance | `chore: update gitignore` |
| build | Build system and dependencies | `build(backend): add EF Core provider` |
| ci | Continuous integration | `ci: add automated build workflow` |
| perf | Performance | `perf(database): add media index` |
| style | Non-functional formatting | `style(backend): format controllers` |

Keep commits atomic, focused and buildable where practical. Review staged changes; explain why in commit bodies when useful. Amend or squash unpublished local commits to improve clarity; avoid rewriting shared history or misrepresenting work. Commit migrations and applicable dependency lockfiles, not secrets, personal media or generated build artifacts. Use `main` as the stable baseline and descriptive feature branches when helpful. Keep remote repository private initially.

## Public portfolio demo (post-MVP)
One codebase, two isolated deployments: public demo and authenticated private archive. Separate databases, storage, credentials and configuration; do not give the public deployment access to private resources. Prefer separate hosts or strong runtime isolation; private archive may remain VPN-only.

- [ ] Seed a demo database with synthetic, public-domain, appropriately licensed or permission-cleared media only.
- [ ] Allow public browsing, playback, albums and search; initially disable uploads, deletions, edits and user administration.
- [ ] Verify isolation and authorization, configure rate limits and monitor application health.
- [ ] Consider a temporary sandbox or demo account for editing/upload features later.
- [ ] Document deployment configuration, secrets management, least privilege and CI/CD.

## Security gates
Use established authentication and password hashing, secure HTTP-only cookies, CSRF protection, HTTPS, authorization for all private endpoints, login rate limiting and preferably MFA. Disable open registration by default. Validate files and storage paths; keep database private, secrets and media out of Git, and private media out of shared caches. Patch dependencies. Test access controls before remote exposure.

## Preservation and recovery
Preserve unchanged originals and metadata. Generate checksums; consider soft deletion and bulk export. Maintain 3-2-1 backups of media and database, including an encrypted off-site copy. Test restoration before importing actual media. RAID is not a backup. Files should remain accessible without this application.

## References
- https://learn.microsoft.com/en-us/dotnet/core/install/linux-ubuntu-install
- https://learn.microsoft.com/en-us/aspnet/core/
- https://react.dev/learn
- https://www.typescriptlang.org/docs/
- https://www.postgresql.org/docs/
- https://ffmpeg.org/documentation.html
- https://learn.microsoft.com/en-us/ef/core/
- https://www.npgsql.org/efcore/
- https://www.conventionalcommits.org/en/v1.0.0/

## Current progress and next action
- [x] Define project objectives, stack, roadmap, security and backup principles.
- [x] Confirm Ubuntu 26.04 development environment.
- [x] Install .NET SDK and verify with disposable Hello World console application.
- [x] Create `MediaArchive/`, `front-end/`, `back-end/` and `.gitignore`.
- [x] Establish commit conventions and SQL/EF Core learning strategy.
- [x] Add isolated portfolio demo to roadmap.
- [ ] Write README (developer will write it).
- [ ] Initialize Git and create initial commit (not yet confirmed).
- [ ] Initialize ASP.NET Core project.
- [ ] Set up Node.js, TypeScript and React.

Next: finish README and repository setup. Begin milestone 1 with .NET project/solution concepts, project templates, controller-based versus Minimal APIs, `.csproj`, `Program.cs`, Kestrel, dependency injection, middleware and HTTP request lifecycle. Create and test a first endpoint before introducing database or media processing dependencies.

Optional documentation: maintain architecture decision records under `docs/adr/` for significant choices (stack, filesystem storage, demo isolation).
