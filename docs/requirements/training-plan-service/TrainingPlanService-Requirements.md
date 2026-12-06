# TrainingPlanService – Software Requirements (SWE.1)

Source: `SwimTrack.Services/TrainingPlanService.cs` (implements `ITrainingPlanService`)
Dependencies: `ITrainingPlanRepository` (mockable), `ITrainingGoalRepository` (mockable), `ISwimmingPoolRepository` (mockable), `IWorkoutRepository` (mockable), `IUnitOfWork` (mockable), `BasicModelValidator` (created internally, not injectable), `DateValidator` (static helper, not injectable).
Response status enum: `ServiceResultStatus` `{ Success = 0, InvalidRequest = 1, NotFound = 2, InvalidOperation = 4 }` (wrapped in `ServiceResult` with `Status`, `Errors`, and `Succeeded`).

Notation: `REQ-TPS-<function>-<nn>`. "Test hint" gives the suggested unit test condition.

---

## 1. GetAllTrainingPlansAsync(string currentUserId)

- REQ-TPS-GETALL-01: Shall delegate to `GetAllTrainingPlansAsync(currentUserId, new GetAllTrainingPlansRequestModel())` (with `Status = null`, `PageNumber = null`, `PageSize = null`) and return `result.Items`.
  Test hint: verify all plans for `currentUserId` across all statuses are returned.
- REQ-TPS-GETALL-02: Shall return all training plans belonging to `currentUserId` without status filtering or paging, ordered according to `REQ-TPS-GETALLF-11` (with nested workouts ordered according to `REQ-TPS-GETALLF-12`).
- REQ-TPS-GETALL-03: Shall return an empty collection when no training plans exist for `currentUserId` (never `null`).

## 2. GetAllTrainingPlansAsync(string currentUserId, GetAllTrainingPlansRequestModel request)

- REQ-TPS-GETALLF-01: Shall read training plans from `_trainingPlanRepository.AllAsNoTracking()`.
  Test hint: verify `AllAsNoTracking()` is called once and `All()` is not called.
- REQ-TPS-GETALLF-02: Shall return only training plans where `UserId == currentUserId`.
  Test hint: seed plans for multiple users and verify plans belonging to other users are excluded.
- REQ-TPS-GETALLF-03: Shall map each matching `TrainingPlan` to `AllTrainingPlansResponseModel` with fields `Id`, `Name` (from `Title`), `TrainingGoal`, `SwimmingPool`, `StartDate`, `EndDate`, `Status`, and `Workouts`.
- REQ-TPS-GETALLF-04: Shall map `TrainingGoal` to `null` when `tp.TrainingGoal == null`; otherwise to `TrainingGoalResponseModel` with `Id`, `Title`, `TargetDistance`, `StartDate`, `EndDate`.
- REQ-TPS-GETALLF-05: Shall map `SwimmingPool` to `null` when `tp.SwimmingPool == null`; otherwise to `SwimmingPoolResponseModel` with `Id`, `Name`, `Length`, `Location`.
- REQ-TPS-GETALLF-06: Shall map `Workouts` (ordered by `Date` ascending, then `Id` ascending) to an array of `WorkoutResponseModel` (`Id`, `Date`, `PlannedDistance`, `PlannedDuration`, `Notes`, `Status`, `Result`), where `Result` is `null` if `w.WorkoutResult == null` or `WorkoutResultResponseModel` (`ActualDistance`, `ActualDuration`, `CompletedAt` from `CompletedOn`, `Notes`, `SwimmingPoolId`, and `SwimmingPool` mapped to `SwimmingPoolResponseModel` or `null`).
- REQ-TPS-GETALLF-07: Shall compute `Status` relative to `DateTime.Today` (`today`) in the following precedence order:
  1. `TrainingPlanStatus.Finished` when `tp.Workouts` is non-empty and has no workout with `Status == WorkoutStatus.Planned` (takes precedence even if `EndDate < today` or `StartDate > today`).
  2. Otherwise `TrainingPlanStatus.Expired` when `tp.EndDate < today`.
  3. Otherwise `TrainingPlanStatus.Upcoming` when `tp.StartDate > today`.
  4. Otherwise `TrainingPlanStatus.Active` (including boundary dates `StartDate == today` or `EndDate == today`, and empty `Workouts` within the active date range).
  Test hint: verify all four statuses, empty `Workouts`, `Finished` precedence over `Expired`/`Upcoming`, and boundary dates equal to `DateTime.Today`.
- REQ-TPS-GETALLF-08: If `request.Status.HasValue` and `Enum.IsDefined(request.Status.Value)` is true, shall filter results to plans whose computed `Status == request.Status.Value`.
- REQ-TPS-GETALLF-09: If `request.Status` is `null` or an undefined `TrainingPlanStatus` value, shall not filter by status.
  Test hint: pass an undefined enum value such as `(TrainingPlanStatus)999` and verify all user plans are returned.
- REQ-TPS-GETALLF-10: Shall return a `PagedResponseModel<AllTrainingPlansResponseModel>` with an empty `Items` collection (never `null`) and `HasMore = false` when no training plans match.
- REQ-TPS-GETALLF-11: Shall order matching training plans ascending by `Status`, then `StartDate`, then `EndDate`, then `Id` (applied after `Status` filtering and before paging).
  Test hint: seed plans across statuses (`Active`, `Upcoming`, `Expired`, `Finished`) and equal dates/statuses; verify ordering by `(Status, StartDate, EndDate, Id)` ascending.
- REQ-TPS-GETALLF-12: Shall order each plan's nested `Workouts` ascending by `Date`, then `Id`.
  Test hint: seed workouts out of chronological order and on the same date with different IDs; verify ascending `(Date, Id)` order.
- REQ-TPS-GETALLF-13: When both `request.PageNumber` and `request.PageSize` are `null`, shall return all matching plans in `Items` with `HasMore = false` without applying `Skip` or `Take`.
- REQ-TPS-GETALLF-14: When either `request.PageNumber` or `request.PageSize` has a value, shall compute `pageNumber = Math.Max(1, request.PageNumber ?? 1)` (`DefaultPageNumber = 1`) and `pageSize = Math.Clamp(request.PageSize ?? 6, 1, 50)` (`DefaultPageSize = 6`, `MaxPageSize = 50`), and apply `Skip((pageNumber - 1) * pageSize)` after filtering and ordering.
  Test hint: verify `PageNumber` `null`/0/negative defaults or clamps to `1`; `PageSize` `null` defaults to `6`, `<= 0` clamps to `1`, `> 50` clamps to `50`; and specifying only one of `PageNumber`/`PageSize` triggers paging.
- REQ-TPS-GETALLF-15: When paging is active, shall query `Take(pageSize + 1)` items; if more than `pageSize` items are returned, shall set `HasMore = true` and trim `Items` to `pageSize`; otherwise shall set `HasMore = false`.
  Test hint: verify exact page boundary (`pageSize` remaining items -> `HasMore = false`, `pageSize + 1` remaining items -> `HasMore = true` with `Items.Count == pageSize`) and requesting past the last page (`Items` empty, `HasMore = false`).

## 3. CreateTrainingPlanAsync(CreateTrainingPlanRequestModel request, string currentUserId)

- REQ-TPS-CREATE-01: Shall validate `request` DataAnnotations via `BasicModelValidator.IsValid(request)` (`Name` is `[Required]` and `[StringLength(100, MinimumLength = 3)]`). For each `ValidationResult`, shall record a `ServiceError` with `PropertyName = error.MemberNames.FirstOrDefault()` and `ErrorMessage = error.ErrorMessage ?? string.Empty`.
- REQ-TPS-CREATE-02: Shall validate the plan period via `DateValidator.ValidatePeriod(request.StartDate, request.EndDate)` (`StartDate.Date <= EndDate.Date`). If invalid, shall record a `ServiceError` with `PropertyName = "EndDate"` and `ErrorMessage = "The end date cannot be before the start date."`.
  Test hint: verify same-day start and end dates (even with different times) are valid, while `EndDate.Date < StartDate.Date` is invalid.
- REQ-TPS-CREATE-03: If `request.TrainingGoalId.HasValue`, shall query `_trainingGoalRepository.AllAsNoTracking()` for a goal with `Id == request.TrainingGoalId.Value && UserId == currentUserId`. If not found (or owned by another user), shall record a `ServiceError` with `PropertyName = "TrainingGoalId"` and `ErrorMessage = "The requested training goal was not found."`.
- REQ-TPS-CREATE-04: If `request.TrainingGoalId.HasValue`, the goal is found, and the plan period is valid (`ValidatePeriod` succeeded), shall validate `DateValidator.ValidatePlanWithinGoalPeriod(request.StartDate, request.EndDate, trainingGoal.StartDate, trainingGoal.EndDate)` (`planStartDate.Date >= goalStartDate.Date && planEndDate.Date <= goalEndDate.Date`). If outside the goal period, shall record a `ServiceError` with `PropertyName = "TrainingGoalId"` and `ErrorMessage = "The training plan period must be within the training goal period."`.
- REQ-TPS-CREATE-05: If `request.TrainingGoalId` is `null`, shall not query `_trainingGoalRepository`. If `ValidatePeriod` failed, shall skip `ValidatePlanWithinGoalPeriod` even if the goal exists.
- REQ-TPS-CREATE-06: If `request.SwimmingPoolId.HasValue`, shall query `_swimmingPoolRepository.AllAsNoTracking()` for a pool with `Id == request.SwimmingPoolId.Value && UserId == currentUserId`. If not found (or owned by another user), shall record a `ServiceError` with `PropertyName = "SwimmingPoolId"` and `ErrorMessage = "The requested swimming pool was not found."`. If `request.SwimmingPoolId` is `null`, shall not query `_swimmingPoolRepository`.
- REQ-TPS-CREATE-07: For each workout at index `i` in `request.Workouts`, shall validate DataAnnotations via `BasicModelValidator.IsValid(workout)` (`PlannedDistance` in `25..20000`, `PlannedDuration` in `1..600`, `Notes` max length `500`). For each `ValidationResult`, shall record a `ServiceError` with `PropertyName = $"Workouts[{i}].{memberName}"` (or `$"Workouts[{i}]"` if `MemberNames` is empty) and `ErrorMessage = error.ErrorMessage ?? string.Empty`.
- REQ-TPS-CREATE-08: For each workout at index `i` in `request.Workouts`, if `ValidatePeriod` succeeded, shall validate `DateValidator.ValidateWorkoutDate(workout.Date, request.StartDate, request.EndDate)` (`workoutDate.Date >= startDate.Date && workoutDate.Date <= endDate.Date`). If outside the plan period, shall record a `ServiceError` with `PropertyName = $"Workouts[{i}].Date"` and `ErrorMessage = "The workout date must be within the training plan period."`. If `ValidatePeriod` failed, shall skip the workout date check.
- REQ-TPS-CREATE-09: Shall accumulate all validation errors from REQ-TPS-CREATE-01 through REQ-TPS-CREATE-08; if any errors exist, shall return `ServiceResult` with `Status = InvalidRequest`, `Succeeded = false`, and `Errors` containing all collected errors, and shall not call `_trainingPlanRepository.AddAsync` or `_unitOfWork.SaveChangesAsync`.
  Test hint: submit multiple invalid fields simultaneously (e.g., short `Name`, invalid period, missing pool, invalid workout) and verify all errors are returned together.
- REQ-TPS-CREATE-10: When validation succeeds, shall construct a `TrainingPlan` with `Title = request.Name`, `TrainingGoalId = request.TrainingGoalId`, `StartDate = request.StartDate`, `EndDate = request.EndDate`, `SwimmingPoolId = request.SwimmingPoolId`, `UserId = currentUserId`, and `Workouts` mapped to `Workout` entities (`Date`, `PlannedDistance`, `PlannedDuration`, `Notes`, with `Status` defaulting to `WorkoutStatus.Planned`).
- REQ-TPS-CREATE-11: Shall call `_trainingPlanRepository.AddAsync(newTrainingPlan)` once, then `_unitOfWork.SaveChangesAsync()` once, and return `ServiceResult.Success()` (`Status = Success`, `Succeeded = true`, empty `Errors`).

## 4. GetTrainingPlanForEditAsync(int id, string currentUserId)

- REQ-TPS-GETEDIT-01: Shall query `_trainingPlanRepository.AllAsNoTracking().Include(tp => tp.Workouts)` for the training plan matching `Id == id && UserId == currentUserId`.
  Test hint: verify `AllAsNoTracking()` is called and plans owned by other users are not returned.
- REQ-TPS-GETEDIT-02: If no matching training plan exists, shall return `null`.
- REQ-TPS-GETEDIT-03: If found, shall return `EditTrainingPlanResponseModel` mapped with `Id`, `Name` (from `Title`), `TrainingGoalId`, `StartDate`, `EndDate`, `SwimmingPoolId`, and `Workouts` as an array of `EditWorkoutResponseModel` (`Id`, `Date`, `PlannedDistance`, `PlannedDuration`, `Notes`, `Status`).
- REQ-TPS-GETEDIT-04: Shall order `Workouts` in `EditTrainingPlanResponseModel` ascending by `Date`, then `Id`.
  Test hint: seed workouts out of chronological order and on the same date with different IDs; verify ascending `(Date, Id)` order.

## 5. EditTrainingPlanAsync(EditTrainingPlanRequestModel request, string currentUserId)

- REQ-TPS-EDIT-01: Shall first perform Phase 1 input and reference validation (accumulating all errors before loading the training plan):
  - DataAnnotations on `request` via `BasicModelValidator.IsValid(request)` (`Name` `[Required]`, `[StringLength(100, MinimumLength = 3)]`).
  - `DateValidator.ValidatePeriod(request.StartDate, request.EndDate)` -> on failure adds `ServiceError("EndDate", "The end date cannot be before the start date.")`.
  - If `request.TrainingGoalId.HasValue`: checks `_trainingGoalRepository.AllAsNoTracking()` for `Id == request.TrainingGoalId.Value && UserId == currentUserId` -> if not found adds `ServiceError("TrainingGoalId", "The requested training goal was not found.")`; else if `ValidatePeriod` succeeded checks `DateValidator.ValidatePlanWithinGoalPeriod(...)` -> on failure adds `ServiceError("TrainingGoalId", "The training plan period must be within the training goal period.")`.
  - If `request.SwimmingPoolId.HasValue`: checks `_swimmingPoolRepository.AllAsNoTracking()` for `Id == request.SwimmingPoolId.Value && UserId == currentUserId` -> if not found adds `ServiceError("SwimmingPoolId", "The requested swimming pool was not found.")`.
  - For each `request.NewWorkouts[i]`: validates DataAnnotations (`PropertyName = $"NewWorkouts[{i}].{memberName}"` or `$"NewWorkouts[{i}]"`), and if `ValidatePeriod` succeeded validates `DateValidator.ValidateWorkoutDate(...)` (`PropertyName = $"NewWorkouts[{i}].Date"`, `ErrorMessage = "The workout date must be within the training plan period."`).
- REQ-TPS-EDIT-02: If any Phase 1 validation errors exist, shall return `ServiceResult` with `Status = InvalidRequest` and all accumulated `Errors`, and shall not query `_trainingPlanRepository.All()`, call `_workoutRepository.RemoveRange`, or call `_unitOfWork.SaveChangesAsync`.
- REQ-TPS-EDIT-03: If Phase 1 validation passes, shall query `_trainingPlanRepository.All().Include(tp => tp.Workouts)` for the training plan matching `Id == request.Id && UserId == currentUserId`.
  Test hint: verify `All()` (tracked) is called rather than `AllAsNoTracking()`.
- REQ-TPS-EDIT-04: If no matching training plan exists (including when owned by another user), shall return `ServiceResult` with `Status = NotFound` and `ServiceError(null, "The requested training plan was not found.")`, and shall not call `_workoutRepository.RemoveRange` or `_unitOfWork.SaveChangesAsync`.
- REQ-TPS-EDIT-05: Shall verify that `request.KeptWorkoutIds` (deduplicated via `ToHashSet()`) is a subset of the existing workout IDs in `requestedTrainingPlan.Workouts`. If any ID in `request.KeptWorkoutIds` does not belong to `requestedTrainingPlan.Workouts`, shall immediately return `ServiceResult` with `Status = InvalidRequest` and `ServiceError(null, "One or more submitted workout IDs do not belong to the requested training plan.")`, without checking kept workout dates, modifying the plan, calling `RemoveRange`, or calling `SaveChangesAsync`.
- REQ-TPS-EDIT-06: For every existing workout in `requestedTrainingPlan.Workouts` whose `Id` is in `request.KeptWorkoutIds`, shall validate `DateValidator.ValidateWorkoutDate(workout.Date, request.StartDate, request.EndDate)`. For each kept workout outside the new period, shall add a `ServiceError` with `PropertyName = null` and `ErrorMessage = $"The existing workout scheduled for {workout.Date:dd.MM.yyyy} falls outside the new training plan period."`.
- REQ-TPS-EDIT-07: If any kept workout fails the date check, shall return `ServiceResult` with `Status = InvalidRequest` and all accumulated kept-workout errors, without modifying the plan, calling `_workoutRepository.RemoveRange`, or calling `_unitOfWork.SaveChangesAsync`.
- REQ-TPS-EDIT-08: Existing workouts whose IDs are not in `request.KeptWorkoutIds` (i.e., workouts being removed) shall not be validated against the updated plan period.
- REQ-TPS-EDIT-09: When all checks pass, shall update `requestedTrainingPlan` with `Title = request.Name`, `TrainingGoalId = request.TrainingGoalId`, `StartDate = request.StartDate`, `EndDate = request.EndDate`, and `SwimmingPoolId = request.SwimmingPoolId`.
- REQ-TPS-EDIT-10: Shall pass an array of all existing workouts not present in `request.KeptWorkoutIds` to `_workoutRepository.RemoveRange(workoutsToRemove)` once (invoked even when no workouts are removed).
- REQ-TPS-EDIT-11: Shall add a new `Workout` entity (`Date`, `PlannedDistance`, `PlannedDuration`, `Notes`, defaulting `Status = WorkoutStatus.Planned`) to `requestedTrainingPlan.Workouts` for each item in `request.NewWorkouts`, preserving kept workouts.
- REQ-TPS-EDIT-12: Shall call `_unitOfWork.SaveChangesAsync()` once and return `ServiceResult.Success()`.

## 6. RemoveTrainingPlanAsync(int id, string currentUserId)

- REQ-TPS-REM-01: Shall query `_trainingPlanRepository.All()` for the training plan matching `Id == id && UserId == currentUserId`.
  Test hint: verify `All()` (tracked) is used rather than `AllAsNoTracking()`.
- REQ-TPS-REM-02: If no matching training plan exists (including when owned by another user), shall return `ServiceResult` with `Status = NotFound` and `ServiceError(null, "The requested training plan was not found.")`, and shall not call `_trainingPlanRepository.Remove` or `_unitOfWork.SaveChangesAsync`.
- REQ-TPS-REM-03: If found, shall call `_trainingPlanRepository.Remove(requestedTrainingPlan)` once, then `_unitOfWork.SaveChangesAsync()` once, and return `ServiceResult.Success()`.

## 7. GetTrainingPlanDetailsAsync(int id, string currentUserId)

- REQ-TPS-DET-01: Shall query `_trainingPlanRepository.AllAsNoTracking()` filtered by `Id == id && UserId == currentUserId`.
  Test hint: verify `AllAsNoTracking()` is used and plans belonging to other users return `null`.
- REQ-TPS-DET-02: If no matching training plan exists, shall return `null`.
- REQ-TPS-DET-03: If found, shall return `TrainingPlanDetailsResponseModel` mapped with `Id`, `Name` (from `Title`), `StartDate`, `EndDate`, nullable `TrainingGoal` (`TrainingGoalResponseModel`), nullable `SwimmingPool` (`SwimmingPoolResponseModel`), and `Workouts` (array of `WorkoutResponseModel` with nested nullable `Result` mapped to `WorkoutResultResponseModel` and nullable `Result.SwimmingPool` mapped to `SwimmingPoolResponseModel`).
- REQ-TPS-DET-04: Shall not compute or expose a `Status` field (`TrainingPlanDetailsResponseModel` has no `Status` property).
- REQ-TPS-DET-05: Shall order `Workouts` in `TrainingPlanDetailsResponseModel` ascending by `Date`, then `Id`.
  Test hint: seed workouts out of chronological order and on the same date with different IDs; verify ascending `(Date, Id)` order.

---

## Non-functional / Testability Notes

- NFR-TPS-01: All public methods are asynchronous and return `Task<...>`.
- NFR-TPS-02: Constructor stores the five injected dependencies (`ITrainingPlanRepository`, `ITrainingGoalRepository`, `ISwimmingPoolRepository`, `IWorkoutRepository`, `IUnitOfWork`); `BasicModelValidator` is instantiated internally (`new()`) and `DateValidator` is static.
- NFR-TPS-03: Read methods (`GetAllTrainingPlansAsync`, `GetTrainingPlanForEditAsync`, `GetTrainingPlanDetailsAsync`) and reference-validation lookups (`ITrainingGoalRepository`, `ISwimmingPoolRepository`) use `AllAsNoTracking()`; mutation methods (`EditTrainingPlanAsync`, `RemoveTrainingPlanAsync`) load target `TrainingPlan` entities using `All()`.
- NFR-TPS-04: Repository mocks returning `IQueryable<T>` must support EF Core async LINQ execution (`FirstOrDefaultAsync`, `ToArrayAsync`), e.g. using `MockQueryable.Moq` (`BuildMock()`).
- NFR-TPS-05: Status computation in `GetAllTrainingPlansAsync` evaluates against `DateTime.Today`, and `DateValidator` compares `.Date` components; unit tests should build date fixtures relative to `DateTime.Today`.
- NFR-TPS-06: Repository or `IUnitOfWork.SaveChangesAsync()` exceptions are not caught by `TrainingPlanService` and shall propagate to the caller.
