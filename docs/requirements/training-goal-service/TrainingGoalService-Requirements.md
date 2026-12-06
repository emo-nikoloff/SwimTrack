# TrainingGoalService – Software Requirements (SWE.1)

Source: `SwimTrack.Services/TrainingGoalService.cs` (implements `ITrainingGoalService`)
Dependencies: `ITrainingGoalRepository` (mockable), `ITrainingPlanRepository` (mockable), `IUnitOfWork` (mockable), `BasicModelValidator` (created internally, not injectable), `DateValidator` (static helper, not injectable).
Response status enum: `ServiceResultStatus` `{ Success = 0, InvalidRequest = 1, NotFound = 2, InvalidOperation = 4 }` (wrapped in `ServiceResult` with `Status`, `Errors`, and `Succeeded`).

Notation: `REQ-TGS-<function>-<nn>`. "Test hint" gives the suggested unit test condition.

---

## 1. CreateTrainingGoalAsync(CreateTrainingGoalRequestModel request, string currentUserId)

- REQ-TGS-CREATE-01: Shall validate `request` DataAnnotations via `BasicModelValidator.IsValid(request)` (`Title` is `[Required]` and `[StringLength(100, MinimumLength = 3)]`; `TargetDistance` is `[Range(25, 100000)]`). For each `ValidationResult`, shall record a `ServiceError` with `PropertyName = error.MemberNames.FirstOrDefault()` and `ErrorMessage = error.ErrorMessage ?? string.Empty`.
- REQ-TGS-CREATE-02: Shall validate the goal period via `DateValidator.ValidatePeriod(request.StartDate, request.EndDate)` (`StartDate.Date <= EndDate.Date`). If invalid, shall record a `ServiceError` with `PropertyName = "EndDate"` and `ErrorMessage = "The end date cannot be before the start date."`.
  Test hint: verify same-day `StartDate.Date == EndDate.Date` (even with different time components) is valid, while `EndDate.Date < StartDate.Date` is invalid.
- REQ-TGS-CREATE-03: Shall accumulate errors from both REQ-TGS-CREATE-01 and REQ-TGS-CREATE-02; if any errors exist, shall return `ServiceResult` with `Status = InvalidRequest`, `Succeeded = false`, and all collected `Errors`, and shall not call `_trainingGoalRepository.AddAsync` or `_unitOfWork.SaveChangesAsync()`.
  Test hint: submit invalid `Title`, out-of-range `TargetDistance`, and `EndDate < StartDate` together and verify all errors are returned.
- REQ-TGS-CREATE-04: When validation succeeds, shall construct a `TrainingGoal` with `Title = request.Title`, `TargetDistance = request.TargetDistance`, `StartDate = request.StartDate`, `EndDate = request.EndDate`, and `UserId = currentUserId`.
- REQ-TGS-CREATE-05: Shall call `_trainingGoalRepository.AddAsync(newTrainingGoal)` once, then `_unitOfWork.SaveChangesAsync()` once, and return `ServiceResult.Success()` (`Status = Success`, `Succeeded = true`, empty `Errors`).

## 2. GetTrainingGoalForEditAsync(int id, string currentUserId)

- REQ-TGS-GETEDIT-01: Shall query `_trainingGoalRepository.AllAsNoTracking()` for a goal matching `tg.Id == id && tg.UserId == currentUserId`.
  Test hint: verify `AllAsNoTracking()` is called once and `All()` is not called; verify goals belonging to other users return `null`.
- REQ-TGS-GETEDIT-02: If no matching training goal exists, shall return `null`.
- REQ-TGS-GETEDIT-03: If found, shall return `EditTrainingGoalResponseModel` mapped with `Id`, `Title`, `TargetDistance`, `StartDate`, and `EndDate`.

## 3. EditTrainingGoalAsync(EditTrainingGoalRequestModel request, string currentUserId)

- REQ-TGS-EDIT-01: Shall first perform Phase 1 input validation (before loading the training goal):
  - DataAnnotations on `request` via `BasicModelValidator.IsValid(request)` (`Title` `[Required]` and `[StringLength(100, MinimumLength = 3)]`; `TargetDistance` `[Range(25, 100000)]`), recording `ServiceError(error.MemberNames.FirstOrDefault(), error.ErrorMessage ?? string.Empty)` for each error.
  - `DateValidator.ValidatePeriod(request.StartDate, request.EndDate)` -> on failure records `ServiceError("EndDate", "The end date cannot be before the start date.")`.
- REQ-TGS-EDIT-02: If any Phase 1 validation errors exist, shall return `ServiceResult` with `Status = InvalidRequest` and all accumulated `Errors`, and shall not query `_trainingGoalRepository.All()` or call `_unitOfWork.SaveChangesAsync()`.
- REQ-TGS-EDIT-03: If Phase 1 validation passes, shall query `_trainingGoalRepository.All().Include(tg => tg.TrainingPlans)` for the goal matching `tg.Id == request.Id && tg.UserId == currentUserId`.
  Test hint: verify `All()` (tracked) is used rather than `AllAsNoTracking()`.
- REQ-TGS-EDIT-04: If no matching training goal exists (including when owned by another user), shall return `ServiceResult` with `Status = NotFound` and `ServiceError(null, "The requested training goal was not found.")`, and shall not call `_unitOfWork.SaveChangesAsync()`.
- REQ-TGS-EDIT-05: For every `TrainingPlan` in `requestedGoal.TrainingPlans`, shall validate `DateValidator.ValidatePlanWithinGoalPeriod(trainingPlan.StartDate, trainingPlan.EndDate, request.StartDate, request.EndDate)` (`planStartDate.Date >= goalStartDate.Date && planEndDate.Date <= goalEndDate.Date`). For each plan falling outside the new goal period, shall record `ServiceError(null, $"The existing training plan “{trainingPlan.Title}” falls outside the new training goal period.")` (with typographic curly quotes `“”`).
  Test hint: test boundary dates where `planStartDate.Date == request.StartDate.Date` and `planEndDate.Date == request.EndDate.Date` (valid), as well as multiple plans outside the new period (verify all conflicting plans produce errors).
- REQ-TGS-EDIT-06: If any associated training plan fails REQ-TGS-EDIT-05, shall return `ServiceResult` with `Status = InvalidRequest` and all accumulated plan-period errors, without modifying `requestedGoal` or calling `_unitOfWork.SaveChangesAsync()`.
- REQ-TGS-EDIT-07: When all checks pass (including when `requestedGoal.TrainingPlans` is empty), shall update `requestedGoal.Title`, `requestedGoal.TargetDistance`, `requestedGoal.StartDate`, and `requestedGoal.EndDate` from `request`, call `_unitOfWork.SaveChangesAsync()` once, and return `ServiceResult.Success()`.

## 4. RemoveTrainingGoalAsync(int id, string currentUserId)

- REQ-TGS-REM-01: Shall query `_trainingGoalRepository.All()` for a goal matching `tg.Id == id && tg.UserId == currentUserId`.
  Test hint: verify `All()` (tracked) is used rather than `AllAsNoTracking()`.
- REQ-TGS-REM-02: If no matching training goal exists (including when owned by another user), shall return `ServiceResult` with `Status = NotFound` and `ServiceError(null, "The requested training goal was not found.")`, and shall not query `_trainingPlanRepository`, call `_trainingGoalRepository.Remove`, or call `_unitOfWork.SaveChangesAsync()`.
- REQ-TGS-REM-03: If found, shall query `_trainingPlanRepository.All()` for all training plans where `tp.TrainingGoalId == id && tp.UserId == currentUserId` and materialize them via `ToArrayAsync()`.
- REQ-TGS-REM-04: Shall disassociate each referencing training plan by setting `trainingPlan.TrainingGoalId = null` and `trainingPlan.TrainingGoal = null` (preserving the training plans themselves).
  Test hint: verify plans referencing the goal have both `TrainingGoalId` and `TrainingGoal` cleared to `null`, while unrelated plans or plans of other users are unaffected.
- REQ-TGS-REM-05: Shall call `_trainingGoalRepository.Remove(requestedGoal)` once, then `_unitOfWork.SaveChangesAsync()` once, and return `ServiceResult.Success()`.
  Test hint: verify `Remove` and `SaveChangesAsync` are also called when zero training plans reference the goal.

## 5. GetTrainingGoalDetailsAsync(int id, string currentUserId)

- REQ-TGS-DET-01: Shall query `_trainingGoalRepository.AllAsNoTracking()` filtered by `tg.Id == id && tg.UserId == currentUserId`.
  Test hint: verify `AllAsNoTracking()` is used and goals owned by other users return `null`.
- REQ-TGS-DET-02: If no matching training goal exists, shall return `null`.
- REQ-TGS-DET-03: If found, shall project and return `TrainingGoalDetailsResponseModel` with `Id`, `Title`, `TargetDistance`, `StartDate`, and `EndDate`.

## 6. GetAllTrainingGoalsAsync(string currentUserId)

- REQ-TGS-GETALL-01: Shall query `_trainingGoalRepository.AllAsNoTracking()` filtered by `tg.UserId == currentUserId`.
  Test hint: seed goals for multiple users and verify only `currentUserId`'s goals are returned.
- REQ-TGS-GETALL-02: Shall project each matching `TrainingGoal` to `AllTrainingGoalsResponseModel` with `Id`, `Title`, `TargetDistance`, `StartDate`, and `EndDate`.
- REQ-TGS-GETALL-03: Shall return an empty collection when no training goals exist for `currentUserId` (never `null`), and shall not apply paging.
- REQ-TGS-GETALL-04: Shall order matching training goals ascending by `StartDate`, then `EndDate`, then `Id` (`OrderBy(tg => tg.StartDate).ThenBy(tg => tg.EndDate).ThenBy(tg => tg.Id)`).
  Test hint: seed goals out of chronological order and with equal `(StartDate, EndDate)` pairs; verify ascending `(StartDate, EndDate, Id)` order.

---

## Non-functional / Testability Notes

- NFR-TGS-01: All public methods are asynchronous and return `Task<...>`.
- NFR-TGS-02: Constructor stores the three injected dependencies (`ITrainingGoalRepository`, `ITrainingPlanRepository`, `IUnitOfWork`); `BasicModelValidator` is instantiated internally (`new()`) and `DateValidator` is static.
- NFR-TGS-03: Read methods (`GetTrainingGoalForEditAsync`, `GetTrainingGoalDetailsAsync`, `GetAllTrainingGoalsAsync`) use `AllAsNoTracking()`; mutation methods (`EditTrainingGoalAsync`, `RemoveTrainingGoalAsync`) use `All()`.
- NFR-TGS-04: Repository mocks returning `IQueryable<T>` must support EF Core async LINQ execution (`FirstOrDefaultAsync`, `ToArrayAsync`), e.g. using `MockQueryable.Moq` (`BuildMock()`).
- NFR-TGS-05: Date period validations compare `.Date` components via `DateValidator`; time-of-day components do not affect boundary comparisons.
- NFR-TGS-06: Repository or `IUnitOfWork.SaveChangesAsync()` exceptions are not caught by `TrainingGoalService` and shall propagate to the caller.
