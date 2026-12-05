# WorkoutService – Software Requirements (SWE.1)

Source: `SwimTrack.Services/WorkoutService.cs` (implements `IWorkoutService`)
Dependencies: `IWorkoutRepository` (mockable), `IWorkoutResultRepository` (mockable), `ISwimmingPoolRepository` (mockable), `IUnitOfWork` (mockable), `BasicModelValidator` (created internally, not injectable), `DateValidator` (static helper, not injectable).
Response status enum: `ServiceResultStatus` `{ Success = 0, InvalidRequest = 1, NotFound = 2, InvalidOperation = 4 }` (wrapped in `ServiceResult` with `Status`, `Errors`, and `Succeeded`).

Notation: `REQ-WS-<function>-<nn>`. "Test hint" gives the suggested unit test condition.

---

## 1. GetWorkoutForEditAsync(int id, int trainingPlanId, string currentUserId)

- REQ-WS-GETEDIT-01: Shall query `_workoutRepository.AllAsNoTracking()` for a workout matching `w.Id == id && w.TrainingPlanId == trainingPlanId && w.TrainingPlan.UserId == currentUserId`.
  Test hint: verify `AllAsNoTracking()` is called once and `All()` is not called; verify workouts belonging to a different `trainingPlanId` or another user are excluded.
- REQ-WS-GETEDIT-02: If no matching workout exists, shall return `null`.
- REQ-WS-GETEDIT-03: If found, shall return `EditWorkoutResponseModel` mapped with `Id`, `Date`, `PlannedDistance`, `PlannedDuration`, `Notes`, and `Status` (regardless of `Status` value).
  Test hint: verify workouts in `Planned`, `Completed`, and `Skipped` statuses are all returned when matched.

## 2. EditWorkoutAsync(int trainingPlanId, EditWorkoutRequestModel request, string currentUserId)

- REQ-WS-EDIT-01: Shall first validate `request` DataAnnotations via `BasicModelValidator.IsValid(request)` (`PlannedDistance` in `25..20000`, `PlannedDuration` in `1..600`, `Notes` max length `500`). For each `ValidationResult`, shall record a `ServiceError` with `PropertyName = error.MemberNames.FirstOrDefault()` and `ErrorMessage = error.ErrorMessage ?? string.Empty` before looking up the workout.
- REQ-WS-EDIT-02: Shall query `_workoutRepository.All().Include(w => w.TrainingPlan)` for the workout matching `w.Id == request.Id && w.TrainingPlanId == trainingPlanId && w.TrainingPlan.UserId == currentUserId` even if `request` failed DataAnnotations validation.
  Test hint: verify `All()` (tracked) is used rather than `AllAsNoTracking()`.
- REQ-WS-EDIT-03: If no matching workout exists (not found, mismatched `trainingPlanId`, or owned by another user), shall return `ServiceResult` with `Status = NotFound` and `ServiceError(null, "The requested workout was not found.")`, and shall not call `_unitOfWork.SaveChangesAsync()`.
  Test hint: submit an invalid `request` for a non-existent workout and verify `NotFound` takes precedence over `InvalidRequest`.
- REQ-WS-EDIT-04: If `requestedWorkout.Status == WorkoutStatus.Planned`, shall validate `DateValidator.ValidateWorkoutDate(request.Date, requestedWorkout.TrainingPlan.StartDate, requestedWorkout.TrainingPlan.EndDate)` (`request.Date.Date >= StartDate.Date && request.Date.Date <= EndDate.Date`). If outside the training plan period, shall record a `ServiceError` with `PropertyName = "Date"` and `ErrorMessage = "The workout date must be within the training plan period."`.
- REQ-WS-EDIT-05: If `requestedWorkout.Status != WorkoutStatus.Planned` (i.e., `Completed` or `Skipped`), shall skip `DateValidator.ValidateWorkoutDate` (even if `request.Date` falls outside the training plan period).
- REQ-WS-EDIT-06: If any validation errors were collected (DataAnnotations and/or `Planned` date validation), shall return `ServiceResult` with `Status = InvalidRequest`, `Succeeded = false`, and all accumulated `Errors`, without modifying the entity or calling `_unitOfWork.SaveChangesAsync()`.
  Test hint: for a `Planned` workout, submit invalid `PlannedDistance` and out-of-range `Date` together and verify both errors are returned; for a `Completed`/`Skipped` workout, verify invalid `PlannedDistance`/`Notes` still returns `InvalidRequest`.
- REQ-WS-EDIT-07: When validation passes and `requestedWorkout.Status == WorkoutStatus.Planned`, shall update `Date`, `PlannedDistance`, `PlannedDuration`, and `Notes` from `request`.
- REQ-WS-EDIT-08: When validation passes and `requestedWorkout.Status != WorkoutStatus.Planned`, shall update only `Notes` from `request`, leaving `Date`, `PlannedDistance`, and `PlannedDuration` unchanged.
- REQ-WS-EDIT-09: Shall call `_unitOfWork.SaveChangesAsync()` once and return `ServiceResult.Success()` (`Status = Success`, `Succeeded = true`, empty `Errors`).

## 3. GetWorkoutForCompletionAsync(int id, int trainingPlanId, string currentUserId)

- REQ-WS-GETCOMP-01: Shall query `_workoutRepository.AllAsNoTracking().Include(w => w.TrainingPlan)` for a workout matching `w.Id == id && w.TrainingPlanId == trainingPlanId && w.TrainingPlan.UserId == currentUserId`.
  Test hint: verify `AllAsNoTracking()` is used and workouts belonging to other plans or users return `null`.
- REQ-WS-GETCOMP-02: If no matching workout exists, shall return `null`.
- REQ-WS-GETCOMP-03: If `requestedWorkout.Status != WorkoutStatus.Planned` or `requestedWorkout.Date.Date > DateTime.Today`, shall return `null`.
  Test hint: verify `Completed` workouts, `Skipped` workouts, and `Planned` workouts scheduled after `DateTime.Today` return `null`; verify a `Planned` workout scheduled on `DateTime.Today` succeeds.
- REQ-WS-GETCOMP-04: Otherwise, shall return `WorkoutResultResponseModel` pre-populated from the workout and its training plan: `ActualDistance = requestedWorkout.PlannedDistance`, `ActualDuration = requestedWorkout.PlannedDuration`, `CompletedAt = requestedWorkout.Date`, `Notes = requestedWorkout.Notes`, and `SwimmingPoolId = requestedWorkout.TrainingPlan.SwimmingPoolId` (with `SwimmingPool` left `null`).

## 4. CompleteWorkoutAsync(int id, int trainingPlanId, CreateWorkoutResultRequestModel request, string currentUserId)

- REQ-WS-COMP-01: Shall first validate `request` DataAnnotations via `BasicModelValidator.IsValid(request)` (`ActualDistance` in `25..20000`, `ActualDuration` in `1..600`, `Notes` max length `500`), recording `ServiceError(error.MemberNames.FirstOrDefault(), error.ErrorMessage ?? string.Empty)` for each error without returning early.
- REQ-WS-COMP-02: Shall query `_workoutRepository.All()` for the workout matching `w.Id == id && w.TrainingPlanId == trainingPlanId && w.TrainingPlan.UserId == currentUserId`.
  Test hint: verify `All()` (tracked) is used.
- REQ-WS-COMP-03: If no matching workout exists, shall immediately return `ServiceResult` with `Status = NotFound` and `ServiceError(null, "The requested workout was not found.")`, taking precedence over DataAnnotations errors, and shall not query `_swimmingPoolRepository` or call `_workoutResultRepository.Add` or `_unitOfWork.SaveChangesAsync()`.
- REQ-WS-COMP-04: If `requestedWorkout.Status != WorkoutStatus.Planned`, shall immediately return `ServiceResult` with `Status = InvalidOperation` and `ServiceError(null, "The workout cannot be completed because it is not in Planned status.")`, taking precedence over DataAnnotations, future-date, completion-date, and swimming-pool checks.
- REQ-WS-COMP-05: If `requestedWorkout.Date.Date > DateTime.Today`, shall immediately return `ServiceResult` with `Status = InvalidOperation` and `ServiceError(null, "The workout cannot be completed because its scheduled date is in the future.")`, taking precedence over DataAnnotations, completion-date, and swimming-pool checks.
  Test hint: verify a workout with `Date.Date == DateTime.Today` is not treated as future and proceeds to completion checks.
- REQ-WS-COMP-06: Shall validate `DateValidator.ValidateWorkoutCompletionDate(request.CompletedAt, requestedWorkout.Date)` (`CompletedAt.Date >= requestedWorkout.Date.Date && CompletedAt.Date <= DateTime.Today`). If invalid, shall record `ServiceError("CompletedAt", "The workout completion date cannot be before the workout date or in the future.")`.
  Test hint: verify boundary dates `CompletedAt.Date == requestedWorkout.Date.Date` and `CompletedAt.Date == DateTime.Today` are valid (ignoring time components).
- REQ-WS-COMP-07: If `request.SwimmingPoolId.HasValue`, shall query `_swimmingPoolRepository.AllAsNoTracking()` for a pool matching `sp.Id == request.SwimmingPoolId.Value && sp.UserId == currentUserId`. If not found (or owned by another user), shall record `ServiceError("SwimmingPoolId", "The requested swimming pool was not found.")`. If `request.SwimmingPoolId` is `null`, shall not query `_swimmingPoolRepository`.
- REQ-WS-COMP-08: If any errors were collected from REQ-WS-COMP-01, REQ-WS-COMP-06, or REQ-WS-COMP-07, shall return `ServiceResult` with `Status = InvalidRequest` and all accumulated `Errors`, without changing `requestedWorkout.Status` or calling `_workoutResultRepository.Add` or `_unitOfWork.SaveChangesAsync()`.
  Test hint: supply invalid `ActualDistance`, invalid `CompletedAt`, and missing `SwimmingPoolId` together and verify all errors are returned.
- REQ-WS-COMP-09: When all checks pass, shall set `requestedWorkout.Status = WorkoutStatus.Completed`, construct a `WorkoutResult` (`ActualDistance = request.ActualDistance`, `ActualDuration = request.ActualDuration`, `CompletedOn = request.CompletedAt`, `Notes = request.Notes`, `SwimmingPoolId = request.SwimmingPoolId`, `WorkoutId = requestedWorkout.Id`), call `_workoutResultRepository.Add(newWorkoutResult)` once, call `_unitOfWork.SaveChangesAsync()` once, and return `ServiceResult.Success()`.

## 5. SkipWorkoutAsync(int id, int trainingPlanId, string currentUserId)

- REQ-WS-SKIP-01: Shall query `_workoutRepository.All()` for a workout matching `w.Id == id && w.TrainingPlanId == trainingPlanId && w.TrainingPlan.UserId == currentUserId`.
  Test hint: verify `All()` (tracked) is used.
- REQ-WS-SKIP-02: If no matching workout exists, shall return `ServiceResult` with `Status = NotFound` and `ServiceError(null, "The requested workout was not found.")`, and shall not call `_unitOfWork.SaveChangesAsync()`.
- REQ-WS-SKIP-03: If `requestedWorkout.Status != WorkoutStatus.Planned`, shall return `ServiceResult` with `Status = InvalidOperation` and `ServiceError(null, "The workout cannot be skipped because it is not in Planned status.")`, and shall not call `_unitOfWork.SaveChangesAsync()`.
- REQ-WS-SKIP-04: If `requestedWorkout.Date.Date > DateTime.Today`, shall return `ServiceResult` with `Status = InvalidOperation` and `ServiceError(null, "The workout cannot be skipped because its scheduled date is in the future.")`, and shall not call `_unitOfWork.SaveChangesAsync()`.
  Test hint: verify a `Planned` workout scheduled for `DateTime.Today` can be skipped.
- REQ-WS-SKIP-05: Otherwise, shall set `requestedWorkout.Status = WorkoutStatus.Skipped`, call `_unitOfWork.SaveChangesAsync()` once, and return `ServiceResult.Success()`.

## 6. PlanAgainWorkoutAsync(int id, int trainingPlanId, string currentUserId)

- REQ-WS-PLANAGAIN-01: Shall query `_workoutRepository.All()` for a workout matching `w.Id == id && w.TrainingPlanId == trainingPlanId && w.TrainingPlan.UserId == currentUserId`.
  Test hint: verify `All()` (tracked) is used.
- REQ-WS-PLANAGAIN-02: If no matching workout exists, shall return `ServiceResult` with `Status = NotFound` and `ServiceError(null, "The requested workout was not found.")`, and shall not call `_unitOfWork.SaveChangesAsync()`.
- REQ-WS-PLANAGAIN-03: If `requestedWorkout.Status != WorkoutStatus.Skipped`, shall return `ServiceResult` with `Status = InvalidOperation` and `ServiceError(null, "The workout cannot be planned again because it is not in Skipped status.")`, and shall not call `_unitOfWork.SaveChangesAsync()`.
  Test hint: verify both `Planned` and `Completed` workouts return `InvalidOperation`.
- REQ-WS-PLANAGAIN-04: Otherwise, shall set `requestedWorkout.Status = WorkoutStatus.Planned` (without restricting by workout `Date`), call `_unitOfWork.SaveChangesAsync()` once, and return `ServiceResult.Success()`.

---

## Non-functional / Testability Notes

- NFR-WS-01: All public methods are asynchronous and return `Task<...>`.
- NFR-WS-02: Constructor stores the four injected dependencies (`IWorkoutRepository`, `IWorkoutResultRepository`, `ISwimmingPoolRepository`, `IUnitOfWork`); `BasicModelValidator` is instantiated internally (`new()`) and `DateValidator` is static.
- NFR-WS-03: Read methods (`GetWorkoutForEditAsync`, `GetWorkoutForCompletionAsync`) and swimming pool lookups (`ISwimmingPoolRepository`) use `AllAsNoTracking()`; mutation methods (`EditWorkoutAsync`, `CompleteWorkoutAsync`, `SkipWorkoutAsync`, `PlanAgainWorkoutAsync`) load target `Workout` entities using `All()`.
- NFR-WS-04: Repository mocks returning `IQueryable<T>` must support EF Core async LINQ execution (`FirstOrDefaultAsync`), e.g. using `MockQueryable.Moq` (`BuildMock()`). In `GetWorkoutForEditAsync`, `CompleteWorkoutAsync`, `SkipWorkoutAsync`, and `PlanAgainWorkoutAsync`, the LINQ predicate accesses `w.TrainingPlan.UserId` without `.Include(w => w.TrainingPlan)`, so mock `Workout` entities must have `TrainingPlan` populated to avoid `NullReferenceException` under in-memory LINQ evaluation.
- NFR-WS-05: Date checks in `GetWorkoutForCompletionAsync`, `CompleteWorkoutAsync`, and `SkipWorkoutAsync` compare `.Date` against `DateTime.Today`; unit tests should construct date fixtures relative to `DateTime.Today`.
- NFR-WS-06: Repository or `IUnitOfWork.SaveChangesAsync()` exceptions are not caught by `WorkoutService` and shall propagate to the caller.
