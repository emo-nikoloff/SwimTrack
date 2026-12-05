using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

using SwimTrack.Data.Contracts;
using SwimTrack.Data.Models;
using SwimTrack.Data.Repository.Contracts;
using SwimTrack.Services.Common.Results;
using SwimTrack.Services.Common.Utilities;
using SwimTrack.Services.Contracts;
using SwimTrack.Services.DTOs.Common;
using SwimTrack.Services.DTOs.SwimmingPool.Response;
using SwimTrack.Services.DTOs.TrainingGoal.Response;
using SwimTrack.Services.DTOs.TrainingPlan.Request;
using SwimTrack.Services.DTOs.TrainingPlan.Response;
using SwimTrack.Services.DTOs.Workout.Request;
using SwimTrack.Services.DTOs.Workout.Response;
using SwimTrack.Services.DTOs.WorkoutResult.Response;
using SwimTrack.Shared.Enums;
using SwimTrack.Shared.Validation;
using static SwimTrack.Shared.Constants.ApplicationDefaults;
using static SwimTrack.Shared.Constants.ApplicationDefaults.Pagination;
using static SwimTrack.Shared.Constants.ValidationMessages.DateValidation;
using static SwimTrack.Shared.Constants.ValidationMessages.SwimmingPoolValidation;
using static SwimTrack.Shared.Constants.ValidationMessages.TrainingGoalValidation;
using static SwimTrack.Shared.Constants.ValidationMessages.TrainingPlanValidation;

namespace SwimTrack.Services;

public class TrainingPlanService : ITrainingPlanService
{
    private readonly ITrainingPlanRepository _trainingPlanRepository;

    private readonly ITrainingGoalRepository _trainingGoalRepository;

    private readonly ISwimmingPoolRepository _swimmingPoolRepository;

    private readonly IWorkoutRepository _workoutRepository;

    private readonly IUnitOfWork _unitOfWork;

    private readonly BasicModelValidator _modelValidator;

    public TrainingPlanService(
        ITrainingPlanRepository trainingPlanRepository,
        ITrainingGoalRepository trainingGoalRepository,
        ISwimmingPoolRepository swimmingPoolRepository,
        IWorkoutRepository workoutRepository,
        IUnitOfWork unitOfWork)
    {
        _trainingPlanRepository = trainingPlanRepository;
        _trainingGoalRepository = trainingGoalRepository;
        _swimmingPoolRepository = swimmingPoolRepository;
        _workoutRepository = workoutRepository;
        _unitOfWork = unitOfWork;
        _modelValidator = new();
    }

    public async Task<IEnumerable<AllTrainingPlansResponseModel>> GetAllTrainingPlansAsync(string currentUserId)
    {
        PagedResponseModel<AllTrainingPlansResponseModel> result =
            await GetAllTrainingPlansAsync(currentUserId, new GetAllTrainingPlansRequestModel());

        return result.Items;
    }

    public async Task<PagedResponseModel<AllTrainingPlansResponseModel>> GetAllTrainingPlansAsync(string currentUserId, GetAllTrainingPlansRequestModel request)
    {
        DateTime today = DateTime.Today;

        IQueryable<AllTrainingPlansResponseModel> query = _trainingPlanRepository
            .AllAsNoTracking()
            .Where(tp => tp.UserId == currentUserId)
            .Select(tp => new AllTrainingPlansResponseModel
            {
                Id = tp.Id,
                Name = tp.Title,
                TrainingGoal = tp.TrainingGoal == null
                    ? null
                    : new TrainingGoalResponseModel
                    {
                        Id = tp.TrainingGoal.Id,
                        Title = tp.TrainingGoal.Title,
                        TargetDistance = tp.TrainingGoal.TargetDistance,
                        StartDate = tp.TrainingGoal.StartDate,
                        EndDate = tp.TrainingGoal.EndDate,
                    },
                SwimmingPool = tp.SwimmingPool == null
                    ? null
                    : new SwimmingPoolResponseModel
                    {
                        Id = tp.SwimmingPool.Id,
                        Name = tp.SwimmingPool.Name,
                        Length = tp.SwimmingPool.Length,
                        Location = tp.SwimmingPool.Location,
                    },
                StartDate = tp.StartDate,
                EndDate = tp.EndDate,
                Status = tp.Workouts.Any() &&
                    !tp.Workouts.Any(w => w.Status == WorkoutStatus.Planned)
                        ? TrainingPlanStatus.Finished
                        : tp.EndDate < today
                            ? TrainingPlanStatus.Expired
                            : tp.StartDate > today
                                ? TrainingPlanStatus.Upcoming
                                : TrainingPlanStatus.Active,
                Workouts = tp.Workouts
                    .OrderBy(w => w.Date)
                    .ThenBy(w => w.Id)
                    .Select(w => new WorkoutResponseModel
                    {
                        Id = w.Id,
                        Date = w.Date,
                        PlannedDistance = w.PlannedDistance,
                        PlannedDuration = w.PlannedDuration,
                        Notes = w.Notes,
                        Status = w.Status,
                        Result = w.WorkoutResult == null
                            ? null
                            : new WorkoutResultResponseModel
                            {
                                ActualDistance = w.WorkoutResult.ActualDistance,
                                ActualDuration = w.WorkoutResult.ActualDuration,
                                CompletedAt = w.WorkoutResult.CompletedOn,
                                Notes = w.WorkoutResult.Notes,
                                SwimmingPoolId = w.WorkoutResult.SwimmingPoolId,
                                SwimmingPool = w.WorkoutResult.SwimmingPool == null
                                    ? null
                                    : new SwimmingPoolResponseModel
                                    {
                                        Id = w.WorkoutResult.SwimmingPool.Id,
                                        Name = w.WorkoutResult.SwimmingPool.Name,
                                        Length = w.WorkoutResult.SwimmingPool.Length,
                                        Location = w.WorkoutResult.SwimmingPool.Location,
                                    },
                            },
                    })
                    .ToArray(),
            });

        if (request.Status.HasValue && Enum.IsDefined(request.Status.Value))
        {
            query = query.Where(tp => tp.Status == request.Status.Value);
        }

        query = query
            .OrderBy(tp => tp.Status)
            .ThenBy(tp => tp.StartDate)
            .ThenBy(tp => tp.EndDate)
            .ThenBy(tp => tp.Id);

        if (!request.PageNumber.HasValue && !request.PageSize.HasValue)
        {
            return new PagedResponseModel<AllTrainingPlansResponseModel>
            {
                Items = await query.ToArrayAsync(),
                HasMore = false,
            };
        }

        int pageNumber = Math.Max(DefaultPageNumber, request.PageNumber ?? DefaultPageNumber);
        int pageSize = Math.Clamp(request.PageSize ?? DefaultPageSize, 1, MaxPageSize);
        int skip = (pageNumber - 1) * pageSize;

        AllTrainingPlansResponseModel[] items = await query
            .Skip(skip)
            .Take(pageSize + 1)
            .ToArrayAsync();

        bool hasMore = items.Length > pageSize;
        if (hasMore)
        {
            items = items
                .Take(pageSize)
                .ToArray();
        }

        return new PagedResponseModel<AllTrainingPlansResponseModel>
        {
            Items = items,
            HasMore = hasMore,
        };
    }

    public async Task<ServiceResult> CreateTrainingPlanAsync(CreateTrainingPlanRequestModel request, string currentUserId)
    {
        List<ServiceError> serviceErrors = new();

        bool isRequestValid = _modelValidator.IsValid(request);
        if (!isRequestValid)
        {
            IReadOnlyCollection<ValidationResult> inputErrors = _modelValidator.ValidationResults;
            foreach (ValidationResult error in inputErrors)
            {
                string? propertyName = error.MemberNames.FirstOrDefault();
                string errorMessage = error.ErrorMessage ?? string.Empty;

                ServiceError serviceError = new(propertyName, errorMessage);

                serviceErrors.Add(serviceError);
            }
        }

        bool isTrainingPlanPeriodValid = DateValidator.ValidatePeriod(
            request.StartDate,
            request.EndDate);
        if (!isTrainingPlanPeriodValid)
        {
            string propertyName = nameof(CreateTrainingPlanRequestModel.EndDate);
            string errorMessage = InvalidTrainingPlanPeriod;

            ServiceError serviceError = new(propertyName, errorMessage);

            serviceErrors.Add(serviceError);
        }

        if (request.TrainingGoalId.HasValue)
        {
            TrainingGoal? trainingGoal = await _trainingGoalRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(tg =>
                    tg.Id == request.TrainingGoalId.Value &&
                    tg.UserId == currentUserId);
            if (trainingGoal == null)
            {
                string propertyName = nameof(CreateTrainingPlanRequestModel.TrainingGoalId);
                string errorMessage = NotFoundTrainingGoal;

                ServiceError serviceError = new(propertyName, errorMessage);

                serviceErrors.Add(serviceError);
            }
            else if (isTrainingPlanPeriodValid)
            {
                bool isPlanWithinGoal = DateValidator.ValidatePlanWithinGoalPeriod(
                    request.StartDate,
                    request.EndDate,
                    trainingGoal.StartDate,
                    trainingGoal.EndDate);
                if (!isPlanWithinGoal)
                {
                    string propertyName = nameof(CreateTrainingPlanRequestModel.TrainingGoalId);
                    string errorMessage = PlanPeriodOutsideGoalPeriod;

                    ServiceError serviceError = new(propertyName, errorMessage);

                    serviceErrors.Add(serviceError);
                }
            }
        }

        if (request.SwimmingPoolId.HasValue)
        {
            SwimmingPool? swimmingPool = await _swimmingPoolRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(sp =>
                    sp.Id == request.SwimmingPoolId.Value &&
                    sp.UserId == currentUserId);
            if (swimmingPool == null)
            {
                string propertyName = nameof(CreateTrainingPlanRequestModel.SwimmingPoolId);
                string errorMessage = NotFoundSwimmingPool;

                ServiceError serviceError = new(propertyName, errorMessage);

                serviceErrors.Add(serviceError);
            }
        }

        for (int i = 0; i < request.Workouts.Count; i++)
        {
            CreateWorkoutRequestModel workout = request.Workouts[i];

            bool isWorkoutRequestValid = _modelValidator.IsValid(workout);
            if (!isWorkoutRequestValid)
            {
                IReadOnlyCollection<ValidationResult> inputErrors = _modelValidator.ValidationResults;
                foreach (ValidationResult error in inputErrors)
                {
                    string? propertyName = error.MemberNames.FirstOrDefault();
                    if (propertyName != null)
                    {
                        propertyName = $"Workouts[{i}].{propertyName}";
                    }
                    else
                    {
                        propertyName = $"Workouts[{i}]";
                    }
                    string errorMessage = error.ErrorMessage ?? string.Empty;

                    ServiceError serviceError = new(propertyName, errorMessage);

                    serviceErrors.Add(serviceError);
                }
            }

            if (isTrainingPlanPeriodValid)
            {
                bool isWorkoutDateInPlanPeriod = DateValidator.ValidateWorkoutDate(
                    workout.Date,
                    request.StartDate,
                    request.EndDate);
                if (!isWorkoutDateInPlanPeriod)
                {
                    string propertyName = $"Workouts[{i}].{nameof(workout.Date)}";
                    string errorMessage = WorkoutDateOutsidePlanPeriod;

                    ServiceError serviceError = new(propertyName, errorMessage);

                    serviceErrors.Add(serviceError);
                }
            }
        }

        if (serviceErrors.Count > 0)
        {
            return ServiceResult.Failure(
                ServiceResultStatus.InvalidRequest,
                serviceErrors);
        }

        TrainingPlan newTrainingPlan = new()
        {
            Title = request.Name,
            TrainingGoalId = request.TrainingGoalId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Workouts = request.Workouts
                .Select(workoutInputModel => new Workout
                {
                    Date = workoutInputModel.Date,
                    PlannedDistance = workoutInputModel.PlannedDistance,
                    PlannedDuration = workoutInputModel.PlannedDuration,
                    Notes = workoutInputModel.Notes,
                })
                .ToArray(),
            SwimmingPoolId = request.SwimmingPoolId,
            UserId = currentUserId,
        };

        await _trainingPlanRepository.AddAsync(newTrainingPlan);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Success();
    }

    public async Task<EditTrainingPlanResponseModel?> GetTrainingPlanForEditAsync(int id, string currentUserId)
    {
        TrainingPlan? requestedTrainingPlan = await _trainingPlanRepository
            .AllAsNoTracking()
            .Include(tp => tp.Workouts)
            .FirstOrDefaultAsync(tp =>
                tp.Id == id &&
                tp.UserId == currentUserId);
        if (requestedTrainingPlan == null)
        {
            return null;
        }

        EditTrainingPlanResponseModel editTrainingPlanResponse = new()
        {
            Id = requestedTrainingPlan.Id,
            Name = requestedTrainingPlan.Title,
            TrainingGoalId = requestedTrainingPlan.TrainingGoalId,
            StartDate = requestedTrainingPlan.StartDate,
            EndDate = requestedTrainingPlan.EndDate,
            Workouts = requestedTrainingPlan.Workouts
                .OrderBy(w => w.Date)
                .ThenBy(w => w.Id)
                .Select(w => new EditWorkoutResponseModel
                {
                    Id = w.Id,
                    Date = w.Date,
                    PlannedDistance = w.PlannedDistance,
                    PlannedDuration = w.PlannedDuration,
                    Notes = w.Notes,
                    Status = w.Status,
                })
                .ToArray(),
            SwimmingPoolId = requestedTrainingPlan.SwimmingPoolId,
        };

        return editTrainingPlanResponse;
    }

    public async Task<ServiceResult> EditTrainingPlanAsync(EditTrainingPlanRequestModel request, string currentUserId)
    {
        List<ServiceError> serviceErrors = new();

        bool isRequestValid = _modelValidator.IsValid(request);
        if (!isRequestValid)
        {
            IReadOnlyCollection<ValidationResult> inputErrors = _modelValidator.ValidationResults;
            foreach (ValidationResult error in inputErrors)
            {
                string? propertyName = error.MemberNames.FirstOrDefault();
                string errorMessage = error.ErrorMessage ?? string.Empty;

                ServiceError serviceError = new(propertyName, errorMessage);

                serviceErrors.Add(serviceError);
            }
        }

        bool isTrainingPlanPeriodValid = DateValidator.ValidatePeriod(
            request.StartDate,
            request.EndDate);
        if (!isTrainingPlanPeriodValid)
        {
            string propertyName = nameof(EditTrainingPlanRequestModel.EndDate);
            string errorMessage = InvalidTrainingPlanPeriod;

            ServiceError serviceError = new(propertyName, errorMessage);

            serviceErrors.Add(serviceError);
        }

        if (request.TrainingGoalId.HasValue)
        {
            TrainingGoal? trainingGoal = await _trainingGoalRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(tg =>
                    tg.Id == request.TrainingGoalId.Value &&
                    tg.UserId == currentUserId);
            if (trainingGoal == null)
            {
                string propertyName = nameof(EditTrainingPlanRequestModel.TrainingGoalId);
                string errorMessage = NotFoundTrainingGoal;

                ServiceError serviceError = new(propertyName, errorMessage);

                serviceErrors.Add(serviceError);
            }
            else if (isTrainingPlanPeriodValid)
            {
                bool isPlanWithinGoal = DateValidator.ValidatePlanWithinGoalPeriod(
                    request.StartDate,
                    request.EndDate,
                    trainingGoal.StartDate,
                    trainingGoal.EndDate);
                if (!isPlanWithinGoal)
                {
                    string propertyName = nameof(EditTrainingPlanRequestModel.TrainingGoalId);
                    string errorMessage = PlanPeriodOutsideGoalPeriod;

                    ServiceError serviceError = new(propertyName, errorMessage);

                    serviceErrors.Add(serviceError);
                }
            }
        }

        if (request.SwimmingPoolId.HasValue)
        {
            SwimmingPool? swimmingPool = await _swimmingPoolRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(sp =>
                    sp.Id == request.SwimmingPoolId.Value &&
                    sp.UserId == currentUserId);
            if (swimmingPool == null)
            {
                string propertyName = nameof(EditTrainingPlanRequestModel.SwimmingPoolId);
                string errorMessage = NotFoundSwimmingPool;

                ServiceError serviceError = new(propertyName, errorMessage);

                serviceErrors.Add(serviceError);
            }
        }

        for (int i = 0; i < request.NewWorkouts.Count; i++)
        {
            CreateWorkoutRequestModel workout = request.NewWorkouts[i];

            bool isWorkoutRequestValid = _modelValidator.IsValid(workout);
            if (!isWorkoutRequestValid)
            {
                IReadOnlyCollection<ValidationResult> inputErrors = _modelValidator.ValidationResults;
                foreach (ValidationResult error in inputErrors)
                {
                    string? propertyName = error.MemberNames.FirstOrDefault();
                    if (propertyName != null)
                    {
                        propertyName = $"NewWorkouts[{i}].{propertyName}";
                    }
                    else
                    {
                        propertyName = $"NewWorkouts[{i}]";
                    }
                    string errorMessage = error.ErrorMessage ?? string.Empty;

                    ServiceError serviceError = new(propertyName, errorMessage);

                    serviceErrors.Add(serviceError);
                }
            }

            if (isTrainingPlanPeriodValid)
            {
                bool isWorkoutDateInPlanPeriod = DateValidator.ValidateWorkoutDate(
                    workout.Date,
                    request.StartDate,
                    request.EndDate);
                if (!isWorkoutDateInPlanPeriod)
                {
                    string propertyName = $"NewWorkouts[{i}].{nameof(workout.Date)}";
                    string errorMessage = WorkoutDateOutsidePlanPeriod;

                    ServiceError serviceError = new(propertyName, errorMessage);

                    serviceErrors.Add(serviceError);
                }
            }
        }

        if (serviceErrors.Count > 0)
        {
            return ServiceResult.Failure(
                ServiceResultStatus.InvalidRequest,
                serviceErrors);
        }

        TrainingPlan? requestedTrainingPlan = await _trainingPlanRepository
            .All()
            .Include(tp => tp.Workouts)
            .FirstOrDefaultAsync(tp =>
                tp.Id == request.Id &&
                tp.UserId == currentUserId);
        if (requestedTrainingPlan == null)
        {
            return ServiceResult.Failure(
                ServiceResultStatus.NotFound,
                NotFoundTrainingPlan);
        }

        HashSet<int> existingWorkoutIds = requestedTrainingPlan.Workouts
            .Select(w => w.Id)
            .ToHashSet();

        HashSet<int> keptWorkoutIds = request.KeptWorkoutIds.ToHashSet();

        // Security check: ensure kept workout IDs actually belong to this training plan
        if (!keptWorkoutIds.IsSubsetOf(existingWorkoutIds))
        {
            return ServiceResult.Failure(
                ServiceResultStatus.InvalidRequest,
                InvalidTrainingPlanWorkout);
        }

        // Validate that kept workouts' dates in DB fall within the (possibly updated) plan period
        IEnumerable<Workout> workoutsToKeep = requestedTrainingPlan.Workouts
            .Where(w => keptWorkoutIds.Contains(w.Id));

        foreach (Workout workout in workoutsToKeep)
        {
            bool isWorkoutDateValid = DateValidator.ValidateWorkoutDate(
                workout.Date,
                request.StartDate,
                request.EndDate);
            if (!isWorkoutDateValid)
            {
                string? propertyName = null;
                string errorMessage = string.Format(
                    ExistingWorkoutOutsidePlanPeriod,
                    workout.Date.ToString(DateTimeFormat));

                ServiceError serviceError = new(propertyName, errorMessage);

                serviceErrors.Add(serviceError);
            }
        }

        if (serviceErrors.Count > 0)
        {
            return ServiceResult.Failure(
                ServiceResultStatus.InvalidRequest,
                serviceErrors);
        }

        // Update plan details
        requestedTrainingPlan.Title = request.Name;
        requestedTrainingPlan.TrainingGoalId = request.TrainingGoalId;
        requestedTrainingPlan.StartDate = request.StartDate;
        requestedTrainingPlan.EndDate = request.EndDate;
        requestedTrainingPlan.SwimmingPoolId = request.SwimmingPoolId;

        // Delete workouts that were removed by the user
        IEnumerable<Workout> workoutsToRemove = requestedTrainingPlan.Workouts
            .Where(w => !keptWorkoutIds.Contains(w.Id))
            .ToArray();

        _workoutRepository.RemoveRange(workoutsToRemove);

        // Add newly created workouts
        foreach (CreateWorkoutRequestModel workoutRequest in request.NewWorkouts)
        {
            requestedTrainingPlan.Workouts.Add(new Workout
            {
                Date = workoutRequest.Date,
                PlannedDistance = workoutRequest.PlannedDistance,
                PlannedDuration = workoutRequest.PlannedDuration,
                Notes = workoutRequest.Notes,
            });
        }

        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Success();
    }

    public async Task<ServiceResult> RemoveTrainingPlanAsync(int id, string currentUserId)
    {
        TrainingPlan? requestedTrainingPlan = await _trainingPlanRepository
            .All()
            .FirstOrDefaultAsync(tp =>
                tp.Id == id &&
                tp.UserId == currentUserId);
        if (requestedTrainingPlan == null)
        {
            return ServiceResult.Failure(
                ServiceResultStatus.NotFound,
                NotFoundTrainingPlan);
        }

        _trainingPlanRepository.Remove(requestedTrainingPlan);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Success();
    }

    public async Task<TrainingPlanDetailsResponseModel?> GetTrainingPlanDetailsAsync(int id, string currentUserId)
    {
        return await _trainingPlanRepository
            .AllAsNoTracking()
            .Where(tp => tp.Id == id && tp.UserId == currentUserId)
            .Select(tp => new TrainingPlanDetailsResponseModel
            {
                Id = tp.Id,
                Name = tp.Title,
                TrainingGoal = tp.TrainingGoal == null
                    ? null
                    : new TrainingGoalResponseModel
                    {
                        Id = tp.TrainingGoal.Id,
                        Title = tp.TrainingGoal.Title,
                        TargetDistance = tp.TrainingGoal.TargetDistance,
                        StartDate = tp.TrainingGoal.StartDate,
                        EndDate = tp.TrainingGoal.EndDate,
                    },
                SwimmingPool = tp.SwimmingPool == null
                    ? null
                    : new SwimmingPoolResponseModel
                    {
                        Id = tp.SwimmingPool.Id,
                        Name = tp.SwimmingPool.Name,
                        Length = tp.SwimmingPool.Length,
                        Location = tp.SwimmingPool.Location,
                    },
                StartDate = tp.StartDate,
                EndDate = tp.EndDate,
                Workouts = tp.Workouts
                    .OrderBy(w => w.Date)
                    .ThenBy(w => w.Id)
                    .Select(w => new WorkoutResponseModel
                    {
                        Id = w.Id,
                        Date = w.Date,
                        PlannedDistance = w.PlannedDistance,
                        PlannedDuration = w.PlannedDuration,
                        Notes = w.Notes,
                        Status = w.Status,
                        Result = w.WorkoutResult == null
                            ? null
                            : new WorkoutResultResponseModel
                            {
                                ActualDistance = w.WorkoutResult.ActualDistance,
                                ActualDuration = w.WorkoutResult.ActualDuration,
                                CompletedAt = w.WorkoutResult.CompletedOn,
                                Notes = w.WorkoutResult.Notes,
                                SwimmingPoolId = w.WorkoutResult.SwimmingPoolId,
                                SwimmingPool = w.WorkoutResult.SwimmingPool == null
                                    ? null
                                    : new SwimmingPoolResponseModel
                                    {
                                        Id = w.WorkoutResult.SwimmingPool.Id,
                                        Name = w.WorkoutResult.SwimmingPool.Name,
                                        Length = w.WorkoutResult.SwimmingPool.Length,
                                        Location = w.WorkoutResult.SwimmingPool.Location,
                                    },
                            },
                    })
                    .ToArray(),
            })
            .FirstOrDefaultAsync();
    }
}
