# SwimTrack

SwimTrack is an ASP.NET Core MVC web application for planning, recording, and
tracking swimming workouts. Users can set personal training goals, manage
swimming pools, build training plans with scheduled workouts, and record actual
results for completed sessions.

The project follows a layered architecture with separate projects for the web
application, web infrastructure, view models, application services, DTOs, data
access, domain models, shared validation logic, and unit tests.

## Features

- User registration, login, and logout through ASP.NET Core Identity with
  role-based access (`User`, `Manager`, `Admin`).
- **Training Dashboard** showing today's, overdue, or next upcoming session,
  overall completion percentage, and total metres swum.
- **Training Plans**:
  - create, view, edit, and remove plans with a title, date range, optional
    training goal, and optional default swimming pool;
  - dynamic client-side addition and removal of workouts (`training-plan-form.js`);
  - status filtering (`All`, `Active`, `Upcoming`, `Expired`, `Finished`);
  - AJAX `"Show more"` pagination (`LoadMore` endpoint + `show-more.js`, 6 plans
    per page).
- **Workout Lifecycle Tracking**:
  - **Planned** — scheduled workout with target distance, duration, and notes;
  - **Completed** — actual distance, duration, completion date, pool, and notes
    recorded in `WorkoutResult`;
  - **Skipped** — skipped session that can be planned again (`PlanAgain`);
  - weekly grouping on plan details pages.
- **Training Goals** — create, edit, view, and remove distance goals with date
  ranges; linked training plans must fall within their goal period.
- **Swimming Pools** — create, edit, view, and remove pools (name, length,
  location) linked to training plans and completed workout results.
- **Admin Area** (`/Admin`):
  - automatic redirection of administrators from `/` to `/Admin/Home` via
    `AdminRedirectionMiddleware`;
  - **User Management** — list users, assign or remove roles, and delete
    accounts with safeguards preventing removal/deletion of the last admin or
    own account, plus Toastr notifications.
- **Error Handling & Security**:
  - custom error pages for `400 Bad Request`, `404 Not Found`, and
    `500 Internal Server Error` via `UseStatusCodePagesWithReExecute`;
  - per-user data isolation (`UserId` ownership checks in all service queries);
  - global `[Authorize]` and `[AutoValidateAntiforgeryToken]` on
    `BaseController`;
  - default Razor HTML encoding against XSS and parameterized EF Core queries
    against SQL injection.

## Application flow

1. A visitor registers or logs in (or uses a seeded account).
2. Regular users land on the training dashboard (`TrainingPlan/All`), where they
   can manage swimming pools, training goals, and training plans.
3. Users create a training plan, optionally link a goal and pool, and add
   workouts dynamically.
4. Planned workouts can be completed with actual results, edited, or skipped
   (and planned again later).
5. Administrators are routed to the `Admin` area, where they manage user roles
   and accounts.

## Technologies

- **C# / .NET 10**
- **ASP.NET Core MVC & Razor Pages (Identity UI)**
- **Entity Framework Core 10**
- **Microsoft SQL Server**
- **Custom Responsive CSS** (`site.css`, `layout.css`, `components.css`,
  `pages.css`, `responsive.css`) & **Bootstrap Icons**
- **jQuery Validation**, **jQuery Unobtrusive Validation**, and **Toastr.js**
- **NUnit 4**, **Moq**, **MockQueryable.Moq**, and **Coverlet**

## Architecture and project structure

```text
SwimTrack/
├── SwimTrack.Data.Common/         Generic IRepository<T> and DB validation constants
├── SwimTrack.Data.Models/         EF Core entities (TrainingPlan, TrainingGoal,
│                                  Workout, WorkoutResult, SwimmingPool)
├── SwimTrack.Data/                SwimTrackDbContext, UnitOfWork, repositories,
│                                  migrations, IdentitySeeder, DI registration
├── SwimTrack.Services.Common/     ServiceResult / ServiceError pattern and
│                                  BasicModelValidator
├── SwimTrack.Services.DTOs/       Request/Response DTOs and PagedResponseModel<T>
├── SwimTrack.Services/            Business services, contracts, and DI registration
├── SwimTrack.Services.Tests/      NUnit unit tests for all application services
├── SwimTrack.Shared/              Enums, constants, validation messages, DateValidator
├── SwimTrack.Web.Infrastructure/  Identity setup, seeding extensions,
│                                  AdminRedirectionMiddleware
├── SwimTrack.Web.ViewModels/      InputModels, ViewModels, and dashboard view logic
├── SwimTrack.Web/                 MVC controllers, Admin area, Identity pages,
│                                  Razor views/partials, static CSS/JS, config
├── docs/requirements/             SWE.1 requirements specifications per service
└── SwimTrack.slnx                 Solution file
```

### Design decisions & layers

- **Repository & Unit of Work**: Data access goes through `BaseRepository<TEntity>`,
  entity-specific repositories, and `IUnitOfWork` in `SwimTrack.Data`.
- **DTO isolation**: Services accept and return DTOs from `SwimTrack.Services.DTOs`
  and never depend on Web ViewModels or EF entities in public contracts.
- **`ServiceResult` pattern**: Business rule and validation failures return
  `ServiceResult` (`Success`, `InvalidRequest`, `NotFound`, `InvalidOperation`)
  with `ServiceError` items instead of throwing exceptions for expected validation
  errors.
- **Reflection-based DI**: `AddApplicationRepositories()` and
  `AddApplicationServices()` automatically register matching `I*Repository` and
  `I*Service` implementations as scoped services.

### Services

- `TrainingPlanService` — CRUD, status computation (`Active`, `Upcoming`,
  `Expired`, `Finished`), status filtering, paging (`Skip`/`Take(pageSize + 1)`),
  and nested workout synchronization on edit.
- `WorkoutService` — workout editing and lifecycle transitions (`Complete`,
  `Skip`, `PlanAgain`) with status and date-rule enforcement.
- `TrainingGoalService` — goal CRUD, validation that existing linked plans stay
  within updated goal dates, and unlinking plans on goal deletion.
- `SwimmingPoolService` — pool CRUD and unlinking plans and workout results on
  pool deletion.

### Validations

Validation is enforced across three layers using shared rules from
`SwimTrack.Shared`:

1. **Client-side**: jQuery Unobtrusive Validation on forms (including dynamically
   added workout cards).
2. **Server-side**: `DataAnnotations` + `IValidatableObject` on InputModels,
   `BasicModelValidator` on service Request DTOs, and `DateValidator` checks
   (plan/goal periods, workout dates within plan range, completion dates not
   before workout date or in the future).
3. **Database**: column lengths, required fields, and SQL Server `CHECK`
   constraints in `SwimTrackDbContext` for positive distances, durations, pool
   lengths, and valid date ranges.

## Seeding

On startup (`Program.cs`), `IdentitySeeder` handles:

- **Default roles** (`UseDefaultRoles`): ensures `User`, `Manager`, and `Admin`
  roles exist.
- **Admin account** (`UseAdminSeeding`): reads `IdentitySeed:AdminAccount:Email`
  and `Password` from configuration and creates the admin user (`EmailConfirmed = true`).
- **Standard user + training data** (`UseUserSeeding`): reads
  `IdentitySeed:UserAccount:Email` and `Password` from configuration; when the
  user is created for the first time, it also seeds 3 swimming pools, 2 training
  goals, and 8 training plans (spanning `Active`, `Upcoming`, `Expired`, and
  `Finished` statuses) with workouts and workout results.

If `AdminAccount` or `UserAccount` credentials are not configured, seeding is
skipped with a warning log (`ILogger.LogWarning`) so the application still starts
normally.

## Testing and coverage

`SwimTrack.Services.Tests` contains **110 NUnit unit tests** (using `Moq` and
`MockQueryable.Moq`) aligned with the SWE.1 specifications in `docs/requirements/`:

- `TrainingPlanServiceTests` — 39 tests
- `WorkoutServiceTests` — 34 tests
- `TrainingGoalServiceTests` — 19 tests
- `SwimmingPoolServiceTests` — 18 tests

Run the test suite:

```bash
dotnet test
```

Measured service-layer coverage (`SwimTrack.Services` via Coverlet): **98.01%
line coverage** (**90.9% branch coverage**).

## Prerequisites

1. [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
2. A local Microsoft SQL Server instance (SQL Server, SQL Server Express, or
   LocalDB).
3. Optional: Entity Framework Core CLI tool, if not already installed:

   ```bash
   dotnet tool install --global dotnet-ef
   ```

## Configuration

The connection string and `IdentitySettings` are configured in
`SwimTrack.Web/appsettings.json` (default `Server=localhost;...`) and overridden
for local development in `SwimTrack.Web/appsettings.Development.json`
(`Server=localhost\SQLEXPRESS;...`). Update `DefaultConnection` if your SQL
Server instance uses a different server name (e.g., `(localdb)\mssqllocaldb`).

To enable automatic seeding of the admin and sample user accounts locally, set
the seed credentials via .NET User Secrets:

```bash
dotnet user-secrets set "IdentitySeed:AdminAccount:Email" "admin@swim.bg" --project SwimTrack.Web
dotnet user-secrets set "IdentitySeed:AdminAccount:Password" "Admin123!" --project SwimTrack.Web

dotnet user-secrets set "IdentitySeed:UserAccount:Email" "user@swim.bg" --project SwimTrack.Web
dotnet user-secrets set "IdentitySeed:UserAccount:Password" "Swimmer123!" --project SwimTrack.Web
```

*(You can also register new accounts directly through the web UI without
configuring User Secrets.)*

## Getting started

Clone the repository and move into its directory:

```bash
git clone https://github.com/emo-nikoloff/SwimTrack.git
cd SwimTrack
```

Restore dependencies:

```bash
dotnet restore
```

Apply the Entity Framework Core migrations to create the database:

```bash
dotnet ef database update --project SwimTrack.Data --startup-project SwimTrack.Web
```

Build the solution:

```bash
dotnet build
```

Run the web application:

```bash
dotnet run --project SwimTrack.Web
```

Open the URL printed by the application and log in with a seeded account or
register a new one. In Visual Studio or JetBrains Rider, `SwimTrack.Web` can be
selected as the startup project and launched directly.
