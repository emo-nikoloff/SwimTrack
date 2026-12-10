# SwimTrack

SwimTrack is an ASP.NET Core MVC web application for planning, recording, and
tracking swimming workouts. Swimmers can define personal distance goals,
maintain a list of swimming pools, organize workouts into structured training
plans, and log actual results for completed sessions.

The project follows a layered architecture with separate projects for the web
application, web infrastructure, view models, application services, DTOs, data
access, domain models, shared validation logic, and unit tests.

## Features

- User registration, login, and logout with
  role-based access (`User`, `Manager`, `Admin`).
- **Training Goals** - create, view, edit, and remove goals with a target distance and date range
- **Training Plans**:
  - create, view, edit, and remove plans with a title, date range, optional
    training goal, and optional default swimming pool
  - dynamic client-side addition and removal of workouts while creating or editing
    a plan
  - status filtering (`All`, `Active`, `Upcoming`, `Expired`, `Finished`) and pagination
  - weekly workout grouping and progress summaries on plan details pages
- **Workout Lifecycle Tracking**:
  - **Planned** - scheduled workout with target distance, duration, and notes
  - **Completed** - actual distance, duration, completion date, optional swimming pool, and notes
    recorded
  - **Skipped** - workout was not completed and can be planned again later
- **Swimming Pools** - create, view, edit, and remove pools with a name, length, and location
- **Training Dashboard** highlighting today's, overdue, or next upcoming
  session alongside overall completion progress and total distance swum
- **Admin Area**:
  - **User Management** - list users, assign or remove roles, and delete
    accounts with safeguards preventing removal/deletion of the last admin or
    own account

## Application flow

1. A visitor registers a new account or logs in with an existing one.
2. Regular users are directed to the training dashboard, from which they can
   manage swimming pools, training goals, and training plans.
3. The user creates a training plan with its date range, optionally associates
   a training goal and default swimming pool, and adds scheduled workouts.
4. From the dashboard or plan details view, the user reviews weekly schedules
   and edits plan details or individual workouts when needed.
5. Each due **Planned** workout can be marked **Completed** by entering actual
   distance, duration, completion date, pool, and notes, or marked **Skipped**.
6. A **Skipped** workout can be planned again to return it to **Planned**
   status, while **Completed** results remain visible alongside the original
   planned targets.
7. Authenticated users in the `Admin` role are redirected from the home page to
   the `Admin` area to manage registered users and role assignments.

## Technologies

- **C# / .NET 10**
- **ASP.NET Core MVC and Razor Pages (Identity UI)**
- **ASP.NET Core Identity**
- **Entity Framework Core 10**
- **Microsoft SQL Server**
- **Responsive CSS and Bootstrap Icons**
- **JavaScript**, **jQuery Validation**, **jQuery Unobtrusive Validation**, and
  **Toastr.js**
- **NUnit 4**, **Moq**, **MockQueryable.Moq**, and **Coverlet**

## Architecture and project structure

```text
SwimTrack/
├── SwimTrack.Data.Common/         Generic IRepository<T> and entity validation constants
├── SwimTrack.Data.Models/         EF Core entities (TrainingPlan, TrainingGoal,
│                                  Workout, WorkoutResult, SwimmingPool)
├── SwimTrack.Data/                SwimTrackDbContext, UnitOfWork, repositories,
│                                  migrations, IdentitySeeder, DI registration
├── SwimTrack.Services.Common/     ServiceResult / ServiceError pattern and
│                                  BasicModelValidator
├── SwimTrack.Services.DTOs/       Request/Response DTOs and PagedResponseModel<T>
├── SwimTrack.Services/            Application services, contracts, and DI registration
├── SwimTrack.Services.Tests/      NUnit unit tests for the service layer
├── SwimTrack.Shared/              Enums, constants, validation messages, DateValidator
├── SwimTrack.Web.Infrastructure/  Identity configuration, seeding extensions,
│                                  AdminRedirectionMiddleware
├── SwimTrack.Web.ViewModels/      InputModels, ViewModels, and dashboard presentation logic
├── SwimTrack.Web/                 MVC controllers, Admin area, Identity pages,
│                                  Razor views/partials, static assets, configuration
├── docs/requirements/             SWE.1 software requirements per service
└── SwimTrack.slnx                 Solution file
```

### Design decisions & layers

- **Layered responsibilities & DTO isolation**: `SwimTrack.Web` handles HTTP
  requests, routing, and presentation through InputModels and ViewModels in
  `SwimTrack.Web.ViewModels`. Controllers map between presentation models and
  DTOs in `SwimTrack.Services.DTOs`, keeping EF Core entities out of views and
  public service contracts.
- **Repository & Unit of Work**: Persistence in `SwimTrack.Data` is abstracted
  behind `IRepository<TEntity>` / `BaseRepository<TEntity>`, entity-specific
  repositories, and `IUnitOfWork` wrapping `SwimTrackDbContext`.
- **`ServiceResult` pattern**: Services communicate outcomes through
  `ServiceResult` (`Success`, `InvalidRequest`, `NotFound`, `InvalidOperation`)
  and `ServiceError` collections instead of throwing exceptions for expected
  validation or business-rule failures.
- **Dependency Injection**: Built-in ASP.NET Core DI is configured via
  per-layer extension methods, including reflection-based scoped registration
  for matching `I*Repository` and `I*Service` implementations.

### Services

- `TrainingPlanService` - manages training plan CRUD operations, derives plan
  status (`Active`, `Upcoming`, `Expired`, `Finished`) from dates and workout
  states, supports status filtering and pagination, and synchronizes kept,
  removed, and newly added workouts when a plan is edited.
- `WorkoutService` - manages workout editing (limiting schedule and target
  changes to `Planned` workouts while still allowing note updates) and enforces
  state and date rules across `Complete`, `Skip`, and `PlanAgain` transitions.
- `TrainingGoalService` - manages training goals, ensures existing linked plans
  still fit within an updated goal period, and clears goal references on linked
  plans when a goal is deleted.
- `SwimmingPoolService` - manages user swimming pools and clears pool
  references on associated training plans and workout results when a pool is
  deleted.

### Validations

Validation is enforced across three layers using shared rules from
`SwimTrack.Shared`:

1. **Client-side**: jQuery Validation and Unobtrusive Validation validate form
   fields in the browser, including dynamically added workout inputs on
   training plan forms.
2. **Server-side**: `DataAnnotations` and `IValidatableObject` validate Web
   InputModels (required fields, length and value constraints, and valid date
   ranges). Application
   services independently validate request DTOs with `BasicModelValidator` and
   check domain rules via `DateValidator` and repository lookups - including
   `StartDate <= EndDate`, workouts falling within their plan period, linked
   plans fitting within their goal period, ownership of referenced goals and
   pools, and preventing completion or skipping of future workouts or
   completion dates earlier than the scheduled workout date.
3. **Database**: EF Core entity mappings and SQL Server `CHECK` constraints in
   `SwimTrackDbContext` enforce required columns, maximum string lengths, `date`
   column types, `EndDate >= StartDate` on plans and goals, and positive values
   (`> 0`) for distances, durations, and pool lengths.

### Security and error handling

- **Authentication & authorization**: Managed through ASP.NET Core Identity
  with roles (`User`, `Manager`, `Admin`). `BaseController` applies
  `[Authorize]` by default (`HomeController` opts out with `[AllowAnonymous]`),
  `BaseAdminController` restricts the `Admin` area to the `Admin` role,
  `AdminRedirectionMiddleware` redirects authenticated administrators from `/`
  to `/Admin/Home`, and security stamps are re-validated every minute.
- **Per-user data isolation**: User-owned entities (`TrainingPlan`,
  `TrainingGoal`, `SwimmingPool`, and related workouts and results) are scoped
  by `UserId` in service operations, including ownership checks on referenced
  goals, pools, and submitted workout IDs during updates.
- **Request & output protections**: `BaseController` applies
  `[AutoValidateAntiforgeryToken]` for CSRF protection on state-changing MVC
  actions. Razor views use default HTML encoding for XSS mitigation. Database
  access uses parameterized EF Core LINQ queries to mitigate SQL injection
  risks. `returnUrl` redirects are validated with `Url.IsLocalUrl` /
  `LocalRedirect`.
- **Error handling**: `Program.cs` routes HTTP error status codes via
  `UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}")` and
  unhandled production exceptions via `UseExceptionHandler("/Home/Error")`,
  rendering custom views for `400 Bad Request`, `404 Not Found`, and
  `500 Internal Server Error` (with a general fallback error view).

## Seeding

On application startup (`Program.cs`), `IdentitySeeder` handles:

- **Default roles** (`UseDefaultRoles`): ensures `User`, `Manager`, and `Admin`
  roles exist.
- **Admin account** (`UseAdminSeeding`): reads `IdentitySeed:AdminAccount:Email`
  and `IdentitySeed:AdminAccount:Password` from configuration. If no user with
  that email exists, it creates the account (`EmailConfirmed = true`) and
  assigns the `Admin` role.
- **Standard user & sample data** (`UseUserSeeding`): reads
  `IdentitySeed:UserAccount:Email` and `IdentitySeed:UserAccount:Password` from
  configuration. When that user does not yet exist, it creates the account
  (`EmailConfirmed = true`), assigns the `User` role, and seeds sample domain
  data for that user: 3 swimming pools, 2 training goals, and 8 training plans
  (across `Active`, `Upcoming`, `Expired`, and `Finished` statuses relative to
  the current date) with planned, completed, and skipped workouts and workout
  results. If the user already exists, both account creation and sample data
  seeding are skipped.

If either account's email or password is missing from configuration, the
corresponding seeding step logs a warning and is skipped so the application
still starts normally.

## Testing and coverage

`SwimTrack.Services.Tests` contains **110 NUnit unit tests** (using `Moq` and
`MockQueryable.Moq`), traceable to the service requirements in
`docs/requirements/`:

- `TrainingPlanServiceTests` - 39 tests
- `WorkoutServiceTests` - 34 tests
- `TrainingGoalServiceTests` - 19 tests
- `SwimmingPoolServiceTests` - 18 tests

Run the unit tests:

```bash
dotnet test
```

Measured code coverage for the **`SwimTrack.Services`** assembly (collected via
Coverlet, covering the business logic in the service layer rather than the
entire solution): **98.01% line coverage** (**90.9% branch coverage**).

## Prerequisites

Install the following before running the application:

1. [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
2. A local Microsoft SQL Server instance (SQL Server, SQL Server Express, or
   LocalDB).
3. Entity Framework Core CLI tool (`dotnet-ef`), if you apply migrations from
   the command line:

   ```bash
   dotnet tool install --global dotnet-ef
   ```

## Configuration

Database connection strings and `IdentitySettings` are defined in
`SwimTrack.Web/appsettings.json` and overridden in the `Development`
environment by `SwimTrack.Web/appsettings.Development.json`:

```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=SwimTrack;Trusted_Connection=True;Encrypt=False"
```

Update `DefaultConnection` (in `SwimTrack.Web/appsettings.Development.json` for
local development) if your SQL Server instance uses a different server name,
such as `Server=localhost...` or Visual Studio LocalDB:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SwimTrack;Trusted_Connection=True;Encrypt=False;MultipleActiveResultSets=true"
```

To enable startup seeding for the administrator and sample user accounts,
configure example credentials with .NET User Secrets (replace the example
values below with your own):

```bash
dotnet user-secrets set "IdentitySeed:AdminAccount:Email" "admin@swim.com" --project SwimTrack.Web
dotnet user-secrets set "IdentitySeed:AdminAccount:Password" "Admin123!" --project SwimTrack.Web

dotnet user-secrets set "IdentitySeed:UserAccount:Email" "swimmer@swim.com" --project SwimTrack.Web
dotnet user-secrets set "IdentitySeed:UserAccount:Password" "Swimmer123!" --project SwimTrack.Web
```

Note that seeded passwords must satisfy the configured `IdentitySettings`
password policy. You can also run the application without User Secrets and
register accounts directly through the web interface.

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

Open the URL printed in the console and sign in with a seeded account or
register a new account. In Visual Studio or JetBrains Rider, select
`SwimTrack.Web` as the startup project and launch it with the standard launch
profile.
