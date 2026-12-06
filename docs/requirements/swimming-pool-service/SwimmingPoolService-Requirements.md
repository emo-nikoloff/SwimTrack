# SwimmingPoolService – Software Requirements (SWE.1)

Source: `SwimTrack.Services/SwimmingPoolService.cs` (implements `ISwimmingPoolService`)
Dependencies: `ISwimmingPoolRepository` (mockable), `ITrainingPlanRepository` (mockable), `IWorkoutResultRepository` (mockable), `IUnitOfWork` (mockable), `BasicModelValidator` (created internally, not injectable).
Response status enum: `ServiceResultStatus` `{ Success = 0, InvalidRequest = 1, NotFound = 2, InvalidOperation = 4 }` (wrapped in `ServiceResult` with `Status`, `Errors`, and `Succeeded`).

Notation: `REQ-SPS-<function>-<nn>`. "Test hint" gives the suggested unit test condition.

---

## 1. CreateSwimmingPoolAsync(CreateSwimmingPoolRequestModel request, string currentUserId)

- REQ-SPS-CREATE-01: Shall validate `request` DataAnnotations via `BasicModelValidator.IsValid(request)` (`Name` is `[Required]` and `[StringLength(100, MinimumLength = 3)]`; `Length` is `[Range(10, 100)]`; `Location` is optional with `[MaxLength(200)]`). For each `ValidationResult`, shall record a `ServiceError` with `PropertyName = error.MemberNames.FirstOrDefault()` and `ErrorMessage = error.ErrorMessage ?? string.Empty`.
  Test hint: verify boundary values (`Name` lengths 2, 3, 100, 101; `Length` 9, 10, 100, 101; `Location` null, length 200, length 201) and verify multiple validation errors are accumulated together.
- REQ-SPS-CREATE-02: If any validation errors exist, shall return `ServiceResult` with `Status = InvalidRequest`, `Succeeded = false`, and all collected `Errors`, and shall not call `_swimmingPoolRepository.AddAsync` or `_unitOfWork.SaveChangesAsync()`.
- REQ-SPS-CREATE-03: When validation succeeds, shall construct a `SwimmingPool` with `Name = request.Name`, `Length = request.Length`, `Location = request.Location`, and `UserId = currentUserId`.
- REQ-SPS-CREATE-04: Shall call `_swimmingPoolRepository.AddAsync(newSwimmingPool)` once, then `_unitOfWork.SaveChangesAsync()` once, and return `ServiceResult.Success()` (`Status = Success`, `Succeeded = true`, empty `Errors`).

## 2. GetSwimmingPoolForEditAsync(int id, string currentUserId)

- REQ-SPS-GETEDIT-01: Shall query `_swimmingPoolRepository.AllAsNoTracking()` for a swimming pool matching `sp.Id == id && sp.UserId == currentUserId`.
  Test hint: verify `AllAsNoTracking()` is called once and `All()` is not called; verify pools belonging to other users return `null`.
- REQ-SPS-GETEDIT-02: If no matching swimming pool exists, shall return `null`.
- REQ-SPS-GETEDIT-03: If found, shall return `EditSwimmingPoolResponseModel` mapped with `Id`, `Name`, `Length`, and `Location`.

## 3. EditSwimmingPoolAsync(EditSwimmingPoolRequestModel request, string currentUserId)

- REQ-SPS-EDIT-01: Shall first validate `request` DataAnnotations via `BasicModelValidator.IsValid(request)` (`Name` `[Required]` and `[StringLength(100, MinimumLength = 3)]`; `Length` `[Range(10, 100)]`; `Location` `[MaxLength(200)]`), recording `ServiceError(error.MemberNames.FirstOrDefault(), error.ErrorMessage ?? string.Empty)` for each error before querying `_swimmingPoolRepository`.
- REQ-SPS-EDIT-02: If any validation errors exist, shall return `ServiceResult` with `Status = InvalidRequest` and all accumulated `Errors`, and shall not query `_swimmingPoolRepository.All()` or call `_unitOfWork.SaveChangesAsync()`.
  Test hint: submit an invalid `request` for a non-existent pool ID and verify `InvalidRequest` is returned without calling `_swimmingPoolRepository.All()`.
- REQ-SPS-EDIT-03: When validation passes, shall query `_swimmingPoolRepository.All()` for the pool matching `sp.Id == request.Id && sp.UserId == currentUserId`.
  Test hint: verify `All()` (tracked) is used rather than `AllAsNoTracking()`.
- REQ-SPS-EDIT-04: If no matching swimming pool exists (including when owned by another user), shall return `ServiceResult` with `Status = NotFound` and `ServiceError(null, "The requested swimming pool was not found.")`, and shall not call `_unitOfWork.SaveChangesAsync()`.
- REQ-SPS-EDIT-05: When found, shall update `requestedPool.Name`, `requestedPool.Length`, and `requestedPool.Location` from `request`, call `_unitOfWork.SaveChangesAsync()` once, and return `ServiceResult.Success()`.

## 4. RemoveSwimmingPoolAsync(int id, string currentUserId)

- REQ-SPS-REM-01: Shall query `_swimmingPoolRepository.All()` for a pool matching `sp.Id == id && sp.UserId == currentUserId`.
  Test hint: verify `All()` (tracked) is used rather than `AllAsNoTracking()`.
- REQ-SPS-REM-02: If no matching swimming pool exists (including when owned by another user), shall return `ServiceResult` with `Status = NotFound` and `ServiceError(null, "The requested swimming pool was not found.")`, and shall not query `_trainingPlanRepository` or `_workoutResultRepository`, call `_swimmingPoolRepository.Remove`, or call `_unitOfWork.SaveChangesAsync()`.
- REQ-SPS-REM-03: If found, shall query `_trainingPlanRepository.All()` for all training plans where `tp.SwimmingPoolId == requestedPool.Id && tp.UserId == currentUserId` and materialize them via `ToArrayAsync()`.
- REQ-SPS-REM-04: Shall disassociate each referencing training plan by setting `trainingPlan.SwimmingPoolId = null` and `trainingPlan.SwimmingPool = null` (preserving the training plans).
  Test hint: verify referencing plans of `currentUserId` have both `SwimmingPoolId` and `SwimmingPool` set to `null`, while unrelated plans or plans of other users remain untouched.
- REQ-SPS-REM-05: Shall query `_workoutResultRepository.All()` for all workout results where `wr.SwimmingPoolId == requestedPool.Id && wr.Workout.TrainingPlan.UserId == currentUserId` and materialize them via `ToArrayAsync()`.
- REQ-SPS-REM-06: Shall disassociate each referencing workout result by setting `workoutResult.SwimmingPoolId = null` and `workoutResult.SwimmingPool = null` (preserving the workout results).
  Test hint: verify referencing workout results belonging to `currentUserId`'s training plans have both `SwimmingPoolId` and `SwimmingPool` set to `null`, while unrelated results or results of other users remain untouched.
- REQ-SPS-REM-07: Shall call `_swimmingPoolRepository.Remove(requestedPool)` once, then `_unitOfWork.SaveChangesAsync()` once, and return `ServiceResult.Success()`.
  Test hint: verify `Remove` and `SaveChangesAsync` are also called when zero training plans and zero workout results reference the pool.

## 5. GetSwimmingPoolDetailsAsync(int id, string currentUserId)

- REQ-SPS-DET-01: Shall query `_swimmingPoolRepository.AllAsNoTracking()` filtered by `sp.Id == id && sp.UserId == currentUserId`.
  Test hint: verify `AllAsNoTracking()` is used and pools owned by other users return `null`.
- REQ-SPS-DET-02: If no matching swimming pool exists, shall return `null`.
- REQ-SPS-DET-03: If found, shall project and return `SwimmingPoolDetailsResponseModel` with `Id`, `Name`, `Length`, and `Location`.

## 6. GetAllSwimmingPoolsAsync(string currentUserId)

- REQ-SPS-GETALL-01: Shall query `_swimmingPoolRepository.AllAsNoTracking()` filtered by `sp.UserId == currentUserId`.
  Test hint: seed pools for multiple users and verify only `currentUserId`'s pools are returned.
- REQ-SPS-GETALL-02: Shall project each matching `SwimmingPool` to `AllSwimmingPoolsResponseModel` with `Id`, `Name`, `Length`, and `Location`.
- REQ-SPS-GETALL-03: Shall return an empty collection when no swimming pools exist for `currentUserId` (never `null`), and shall not apply paging.
- REQ-SPS-GETALL-04: Shall order matching swimming pools ascending by `Name`, then `Id` (`OrderBy(sp => sp.Name).ThenBy(sp => sp.Id)`).
  Test hint: seed pools with unsorted names and duplicate names having different IDs; verify ascending `(Name, Id)` order.

---

## Non-functional / Testability Notes

- NFR-SPS-01: All public methods are asynchronous and return `Task<...>`.
- NFR-SPS-02: Constructor stores the four injected dependencies (`ISwimmingPoolRepository`, `ITrainingPlanRepository`, `IWorkoutResultRepository`, `IUnitOfWork`); `BasicModelValidator` is instantiated internally (`new()`).
- NFR-SPS-03: Read methods (`GetSwimmingPoolForEditAsync`, `GetSwimmingPoolDetailsAsync`, `GetAllSwimmingPoolsAsync`) use `AllAsNoTracking()`; mutation methods (`EditSwimmingPoolAsync`, `RemoveSwimmingPoolAsync`) use `All()`.
- NFR-SPS-04: Repository mocks returning `IQueryable<T>` must support EF Core async LINQ execution (`FirstOrDefaultAsync`, `ToArrayAsync`), e.g. using `MockQueryable.Moq` (`BuildMock()`). In `RemoveSwimmingPoolAsync`, the `IWorkoutResultRepository` predicate accesses `wr.Workout.TrainingPlan.UserId` without `.Include(...)`, so mock `WorkoutResult` entities must have `Workout` and `Workout.TrainingPlan` populated to avoid `NullReferenceException` under in-memory LINQ evaluation.
- NFR-SPS-05: Repository or `IUnitOfWork.SaveChangesAsync()` exceptions are not caught by `SwimmingPoolService` and shall propagate to the caller.
