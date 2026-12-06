using MockQueryable;
using Moq;

using SwimTrack.Data.Contracts;
using SwimTrack.Data.Models;
using SwimTrack.Data.Repository.Contracts;
using SwimTrack.Services.Common.Results;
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

namespace SwimTrack.Services.Tests;

[TestFixture]
public class TrainingPlanServiceTests
{
    private const string FirstUserId = "a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d";
    private const string SecondUserId = "b2c3d4e5-f6a7-4b8c-9d0e-1f2a3b4c5d6e";

    private Mock<ITrainingPlanRepository> _trainingPlanRepositoryMock = null!;
    private Mock<ITrainingGoalRepository> _trainingGoalRepositoryMock = null!;
    private Mock<ISwimmingPoolRepository> _swimmingPoolRepositoryMock = null!;
    private Mock<IWorkoutRepository> _workoutRepositoryMock = null!;
    private Mock<IUnitOfWork> _unitOfWorkMock = null!;

    private ITrainingPlanService _trainingPlanService = null!;

    [SetUp]
    public void SetUp()
    {
        _trainingPlanRepositoryMock = new();
        _trainingGoalRepositoryMock = new();
        _swimmingPoolRepositoryMock = new();
        _workoutRepositoryMock = new();
        _unitOfWorkMock = new();

        _trainingPlanService = new TrainingPlanService(
            _trainingPlanRepositoryMock.Object,
            _trainingGoalRepositoryMock.Object,
            _swimmingPoolRepositoryMock.Object,
            _workoutRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-GETALL-01")]
    [Property("Requirement", "REQ-TPS-GETALL-02")]
    [Property("Requirement", "REQ-TPS-GETALLF-01")]
    [Property("Requirement", "REQ-TPS-GETALLF-02")]
    [Property("Requirement", "REQ-TPS-GETALLF-03")]
    [Property("Requirement", "REQ-TPS-GETALLF-04")]
    [Property("Requirement", "REQ-TPS-GETALLF-05")]
    [Property("Requirement", "REQ-TPS-GETALLF-06")]
    [Property("Requirement", "REQ-TPS-GETALLF-07")]
    [Property("Requirement", "REQ-TPS-GETALLF-13")]
    public async Task GetAllTrainingPlansAsync_ReturnsMappedTrainingPlans_Positive()
    {
        // Arrange
        List<TrainingPlan> trainingPlansMock = new()
        {
            new TrainingPlan
            {
                Id = 1,
                Title = "Endurance Base Plan",
                TrainingGoalId = 1,
                TrainingGoal = new TrainingGoal
                {
                    Id = 1,
                    Title = "10km Monthly Goal",
                    TargetDistance = 10000,
                    StartDate = DateTime.Today.AddDays(-10),
                    EndDate = DateTime.Today.AddDays(20),
                    UserId = FirstUserId,
                },
                SwimmingPoolId = 1,
                SwimmingPool = new SwimmingPool
                {
                    Id = 1,
                    Name = "Spartak Olympic Pool",
                    Length = 50,
                    Location = "Sofia",
                    UserId = FirstUserId,
                },
                StartDate = DateTime.Today.AddDays(-7),
                EndDate = DateTime.Today.AddDays(14),
                UserId = FirstUserId,
                Workouts = new List<Workout>
                {
                    new Workout
                    {
                        Id = 1,
                        Date = DateTime.Today.AddDays(-2),
                        PlannedDistance = 2000,
                        PlannedDuration = 45,
                        Notes = "Steady aerobic pace",
                        Status = WorkoutStatus.Completed,
                        TrainingPlanId = 1,
                        WorkoutResult = new WorkoutResult
                        {
                            Id = 1,
                            ActualDistance = 2100,
                            ActualDuration = 44,
                            CompletedOn = DateTime.Today.AddDays(-2),
                            Notes = "Felt strong",
                            SwimmingPoolId = 1,
                            SwimmingPool = new SwimmingPool
                            {
                                Id = 1,
                                Name = "Spartak Olympic Pool",
                                Length = 50,
                                Location = "Sofia",
                                UserId = FirstUserId,
                            },
                            WorkoutId = 1,
                        },
                    },
                    new Workout
                    {
                        Id = 2,
                        Date = DateTime.Today.AddDays(2),
                        PlannedDistance = 2500,
                        PlannedDuration = 55,
                        Notes = "Threshold intervals",
                        Status = WorkoutStatus.Planned,
                        TrainingPlanId = 1,
                    },
                },
            },
            new TrainingPlan
            {
                Id = 2,
                Title = "Sprint Preparation",
                TrainingGoalId = null,
                TrainingGoal = null,
                SwimmingPoolId = null,
                SwimmingPool = null,
                StartDate = DateTime.Today.AddDays(5),
                EndDate = DateTime.Today.AddDays(25),
                UserId = FirstUserId,
                Workouts = new List<Workout>(),
            },
            new TrainingPlan
            {
                Id = 3,
                Title = "Recovery Week",
                TrainingGoalId = 2,
                TrainingGoal = new TrainingGoal
                {
                    Id = 2,
                    Title = "5km Recovery Goal",
                    TargetDistance = 5000,
                    StartDate = DateTime.Today.AddDays(-25),
                    EndDate = DateTime.Today.AddDays(-5),
                    UserId = SecondUserId,
                },
                SwimmingPoolId = 2,
                SwimmingPool = new SwimmingPool
                {
                    Id = 2,
                    Name = "Diana Pool",
                    Length = 25,
                    Location = "Sofia",
                    UserId = SecondUserId,
                },
                StartDate = DateTime.Today.AddDays(-20),
                EndDate = DateTime.Today.AddDays(-10),
                UserId = SecondUserId,
                Workouts = new List<Workout>
                {
                    new Workout
                    {
                        Id = 3,
                        Date = DateTime.Today.AddDays(-15),
                        PlannedDistance = 1200,
                        PlannedDuration = 30,
                        Notes = "Easy technique drills",
                        Status = WorkoutStatus.Completed,
                        TrainingPlanId = 3,
                    },
                },
            },
        };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        DateTime today = DateTime.Today;

        IEnumerable<AllTrainingPlansResponseModel> expectedResult = trainingPlansMock
            .Where(tp => tp.UserId == FirstUserId)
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
            .ToArray();

        // Act
        IEnumerable<AllTrainingPlansResponseModel> actualResult = await _trainingPlanService
            .GetAllTrainingPlansAsync(FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());
    }

    [Test]
    [Property("Requirement", "REQ-TPS-GETALL-02")]
    [Property("Requirement", "REQ-TPS-GETALLF-07")]
    [Property("Requirement", "REQ-TPS-GETALLF-11")]
    [Property("Requirement", "REQ-TPS-GETALLF-12")]
    public async Task GetAllTrainingPlansAsync_ReturnsPlansAndWorkoutsInCanonicalOrder_Positive()
    {
        // Arrange
        DateTime today = DateTime.Today;
        List<TrainingPlan> trainingPlansMock = new()
        {
            new TrainingPlan
            {
                Id = 1,
                Title = "Finished Plan",
                StartDate = today.AddDays(-10),
                EndDate = today.AddDays(10),
                UserId = FirstUserId,
                Workouts = new List<Workout>
                {
                    new Workout { Id = 10, Date = today.AddDays(-2), PlannedDistance = 1000, PlannedDuration = 30, Status = WorkoutStatus.Completed },
                },
            },
            new TrainingPlan
            {
                Id = 2,
                Title = "Upcoming Plan",
                StartDate = today.AddDays(3),
                EndDate = today.AddDays(20),
                UserId = FirstUserId,
                Workouts = new List<Workout>(),
            },
            new TrainingPlan
            {
                Id = 4,
                Title = "Active Plan Higher Id",
                StartDate = today.AddDays(-1),
                EndDate = today.AddDays(10),
                UserId = FirstUserId,
                Workouts = new List<Workout>
                {
                    new Workout { Id = 30, Date = today.AddDays(2), PlannedDistance = 1000, PlannedDuration = 30, Status = WorkoutStatus.Planned },
                    new Workout { Id = 22, Date = today, PlannedDistance = 1000, PlannedDuration = 30, Status = WorkoutStatus.Planned },
                    new Workout { Id = 21, Date = today, PlannedDistance = 1000, PlannedDuration = 30, Status = WorkoutStatus.Planned },
                },
            },
            new TrainingPlan
            {
                Id = 3,
                Title = "Active Plan Lower Id",
                StartDate = today.AddDays(-1),
                EndDate = today.AddDays(10),
                UserId = FirstUserId,
                Workouts = new List<Workout>(),
            },
        };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        // Act
        AllTrainingPlansResponseModel[] actualResult = (await _trainingPlanService
            .GetAllTrainingPlansAsync(FirstUserId))
            .ToArray();

        // Assert
        Assert.That(actualResult.Select(tp => tp.Id), Is.EqualTo(new[] { 3, 4, 2, 1 }));
        Assert.That(actualResult[1].Workouts.Select(w => w.Id), Is.EqualTo(new[] { 21, 22, 30 }));
    }

    [Test]
    [Property("Requirement", "REQ-TPS-GETALL-03")]
    [Property("Requirement", "REQ-TPS-GETALLF-10")]
    public async Task GetAllTrainingPlansAsync_ReturnsEmptyCollectionWhenNoTrainingPlansExist_Positive()
    {
        // Arrange
        List<TrainingPlan> trainingPlansMock = new();

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        // Act
        IEnumerable<AllTrainingPlansResponseModel> actualResult = await _trainingPlanService
            .GetAllTrainingPlansAsync(SecondUserId);

        // Assert
        Assert.That(actualResult, Is.Empty);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-GETALLF-11")]
    [Property("Requirement", "REQ-TPS-GETALLF-14")]
    [Property("Requirement", "REQ-TPS-GETALLF-15")]
    public async Task GetAllTrainingPlansAsync_WithPagination_ReturnsFirstPageAndHasMoreTrue_Positive()
    {
        // Arrange
        DateTime today = DateTime.Today;
        List<TrainingPlan> trainingPlansMock = Enumerable.Range(1, 5)
            .Select(i => new TrainingPlan
            {
                Id = i,
                Title = $"Plan {i}",
                StartDate = today.AddDays(-i),
                EndDate = today.AddDays(10),
                UserId = FirstUserId,
            })
            .ToList();

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        GetAllTrainingPlansRequestModel request = new()
        {
            PageNumber = 1,
            PageSize = 2,
        };

        // Act
        PagedResponseModel<AllTrainingPlansResponseModel> result = await _trainingPlanService
            .GetAllTrainingPlansAsync(FirstUserId, request);

        // Assert
        Assert.That(result.HasMore, Is.True);
        Assert.That(result.Items.Select(tp => tp.Id), Is.EqualTo(new[] { 5, 4 }));
    }

    [Test]
    [Property("Requirement", "REQ-TPS-GETALLF-11")]
    [Property("Requirement", "REQ-TPS-GETALLF-14")]
    [Property("Requirement", "REQ-TPS-GETALLF-15")]
    public async Task GetAllTrainingPlansAsync_WithPagination_ReturnsLastPageAndHasMoreFalseWhenExactMultiple_Positive()
    {
        // Arrange
        DateTime today = DateTime.Today;
        List<TrainingPlan> trainingPlansMock = Enumerable.Range(1, 4)
            .Select(i => new TrainingPlan
            {
                Id = i,
                Title = $"Plan {i}",
                StartDate = today.AddDays(-1),
                EndDate = today.AddDays(10),
                UserId = FirstUserId,
            })
            .ToList();

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        GetAllTrainingPlansRequestModel request = new()
        {
            PageNumber = 2,
            PageSize = 2,
        };

        // Act
        PagedResponseModel<AllTrainingPlansResponseModel> result = await _trainingPlanService
            .GetAllTrainingPlansAsync(FirstUserId, request);

        // Assert
        Assert.That(result.HasMore, Is.False);
        Assert.That(result.Items.Select(tp => tp.Id), Is.EqualTo(new[] { 3, 4 }));
    }

    [Test]
    [Property("Requirement", "REQ-TPS-GETALLF-07")]
    [Property("Requirement", "REQ-TPS-GETALLF-08")]
    [Property("Requirement", "REQ-TPS-GETALLF-11")]
    [Property("Requirement", "REQ-TPS-GETALLF-14")]
    [Property("Requirement", "REQ-TPS-GETALLF-15")]
    public async Task GetAllTrainingPlansAsync_WithStatusFilterAndPagination_FiltersOrdersAndPaginates_Positive()
    {
        // Arrange
        DateTime today = DateTime.Today;
        List<TrainingPlan> trainingPlansMock = new()
        {
            new TrainingPlan { Id = 1, Title = "Expired", StartDate = today.AddDays(-10), EndDate = today.AddDays(-1), UserId = FirstUserId },
            new TrainingPlan { Id = 2, Title = "Active 1", StartDate = today.AddDays(-1), EndDate = today.AddDays(10), UserId = FirstUserId },
            new TrainingPlan { Id = 3, Title = "Active 2", StartDate = today.AddDays(-2), EndDate = today.AddDays(10), UserId = FirstUserId },
            new TrainingPlan { Id = 4, Title = "Active 3", StartDate = today, EndDate = today.AddDays(10), UserId = FirstUserId },
            new TrainingPlan { Id = 5, Title = "Upcoming", StartDate = today.AddDays(5), EndDate = today.AddDays(15), UserId = FirstUserId },
        };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        GetAllTrainingPlansRequestModel request = new()
        {
            Status = TrainingPlanStatus.Active,
            PageNumber = 1,
            PageSize = 2,
        };

        // Act
        PagedResponseModel<AllTrainingPlansResponseModel> result = await _trainingPlanService
            .GetAllTrainingPlansAsync(FirstUserId, request);

        // Assert
        Assert.That(result.HasMore, Is.True);
        Assert.That(result.Items.Select(tp => tp.Id), Is.EqualTo(new[] { 3, 2 }));
    }

    [Test]
    [Property("Requirement", "REQ-TPS-GETALLF-14")]
    [Property("Requirement", "REQ-TPS-GETALLF-15")]
    public async Task GetAllTrainingPlansAsync_WithInvalidPaginationParameters_NormalizesAndHandlesOutOfRangePage_Positive()
    {
        // Arrange
        DateTime today = DateTime.Today;
        List<TrainingPlan> trainingPlansMock = new()
        {
            new TrainingPlan
            {
                Id = 1,
                Title = "Active 1",
                StartDate = today.AddDays(-1),
                EndDate = today.AddDays(10),
                UserId = FirstUserId
            },
            new TrainingPlan
            {
                Id = 2,
                Title = "Active 2",
                StartDate = today,
                EndDate = today.AddDays(10),
                UserId = FirstUserId
            },
        };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        // Act
        PagedResponseModel<AllTrainingPlansResponseModel> invalidPageResult = await _trainingPlanService
            .GetAllTrainingPlansAsync(FirstUserId, new GetAllTrainingPlansRequestModel
            {
                PageNumber = 0,
                PageSize = 1000,
            });

        PagedResponseModel<AllTrainingPlansResponseModel> outOfRangeResult = await _trainingPlanService
            .GetAllTrainingPlansAsync(FirstUserId, new GetAllTrainingPlansRequestModel
            {
                PageNumber = 10,
                PageSize = 2,
            });

        // Assert
        Assert.That(invalidPageResult.Items.Count, Is.EqualTo(2));
        Assert.That(invalidPageResult.HasMore, Is.False);
        Assert.That(outOfRangeResult.Items, Is.Empty);
        Assert.That(outOfRangeResult.HasMore, Is.False);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-CREATE-05")]
    [Property("Requirement", "REQ-TPS-CREATE-06")]
    [Property("Requirement", "REQ-TPS-CREATE-10")]
    [Property("Requirement", "REQ-TPS-CREATE-11")]
    public async Task CreateTrainingPlanAsync_ReturnsSuccessWhenRequestIsValidWithoutOptionalEntities_Positive()
    {
        // Arrange
        CreateTrainingPlanRequestModel requestMock = new()
        {
            Name = "Endurance Base Plan",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(14),
        };

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .CreateTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _trainingPlanRepositoryMock.Verify(tp => tp.AddAsync(It.IsAny<TrainingPlan>()), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-CREATE-03")]
    [Property("Requirement", "REQ-TPS-CREATE-04")]
    [Property("Requirement", "REQ-TPS-CREATE-06")]
    [Property("Requirement", "REQ-TPS-CREATE-07")]
    [Property("Requirement", "REQ-TPS-CREATE-08")]
    [Property("Requirement", "REQ-TPS-CREATE-10")]
    [Property("Requirement", "REQ-TPS-CREATE-11")]
    public async Task CreateTrainingPlanAsync_ReturnsSuccessWhenRequestWithGoalPoolAndWorkoutsIsValid_Positive()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new()
        {
            new TrainingGoal
            {
                Id = 1,
                Title = "10km Monthly Goal",
                TargetDistance = 10000,
                StartDate = DateTime.Today.AddDays(-5),
                EndDate = DateTime.Today.AddDays(25),
                UserId = FirstUserId,
            },
        };

        List<SwimmingPool> swimmingPoolsMock = new()
        {
            new SwimmingPool
            {
                Id = 1,
                Name = "Spartak Olympic Pool",
                Length = 50,
                Location = "Sofia",
                UserId = FirstUserId,
            },
        };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        CreateTrainingPlanRequestModel requestMock = new()
        {
            Name = "Sprint Preparation",
            TrainingGoalId = 1,
            SwimmingPoolId = 1,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(14),
            Workouts = new List<CreateWorkoutRequestModel>
            {
                new CreateWorkoutRequestModel
                {
                    Date = DateTime.Today.AddDays(2),
                    PlannedDistance = 2000,
                    PlannedDuration = 45,
                    Notes = "Steady aerobic pace",
                },
            },
        };

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .CreateTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _trainingPlanRepositoryMock.Verify(tp => tp.AddAsync(It.IsAny<TrainingPlan>()), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-CREATE-01")]
    [Property("Requirement", "REQ-TPS-CREATE-09")]
    public async Task CreateTrainingPlanAsync_ReturnsInvalidRequestWhenNameIsInvalid_Negative()
    {
        // Arrange
        CreateTrainingPlanRequestModel requestMock = new()
        {
            Name = "Ab",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .CreateTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.AddAsync(It.IsAny<TrainingPlan>()), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-CREATE-02")]
    [Property("Requirement", "REQ-TPS-CREATE-09")]
    public async Task CreateTrainingPlanAsync_ReturnsInvalidRequestWhenEndDateIsBeforeStartDate_Negative()
    {
        // Arrange
        CreateTrainingPlanRequestModel requestMock = new()
        {
            Name = "Endurance Base Plan",
            StartDate = DateTime.Today.AddDays(7),
            EndDate = DateTime.Today,
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .CreateTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.AddAsync(It.IsAny<TrainingPlan>()), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-CREATE-03")]
    [Property("Requirement", "REQ-TPS-CREATE-09")]
    public async Task CreateTrainingPlanAsync_ReturnsInvalidRequestWhenTrainingGoalIsNotFound_Negative()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new();

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        CreateTrainingPlanRequestModel requestMock = new()
        {
            Name = "Endurance Base Plan",
            TrainingGoalId = 99,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .CreateTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.AddAsync(It.IsAny<TrainingPlan>()), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-CREATE-03")]
    [Property("Requirement", "REQ-TPS-CREATE-09")]
    public async Task CreateTrainingPlanAsync_ReturnsInvalidRequestWhenTrainingGoalBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new()
        {
            new TrainingGoal
            {
                Id = 1,
                Title = "Other User Goal",
                TargetDistance = 10000,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(30),
                UserId = SecondUserId,
            },
        };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        CreateTrainingPlanRequestModel requestMock = new()
        {
            Name = "Endurance Base Plan",
            TrainingGoalId = 1,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .CreateTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.AddAsync(It.IsAny<TrainingPlan>()), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-CREATE-04")]
    [Property("Requirement", "REQ-TPS-CREATE-09")]
    public async Task CreateTrainingPlanAsync_ReturnsInvalidRequestWhenPlanPeriodIsOutsideGoalPeriod_Negative()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new()
        {
            new TrainingGoal
            {
                Id = 1,
                Title = "10km Monthly Goal",
                TargetDistance = 10000,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(10),
                UserId = FirstUserId,
            },
        };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        CreateTrainingPlanRequestModel requestMock = new()
        {
            Name = "Endurance Base Plan",
            TrainingGoalId = 1,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(20),
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .CreateTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.AddAsync(It.IsAny<TrainingPlan>()), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-CREATE-06")]
    [Property("Requirement", "REQ-TPS-CREATE-09")]
    public async Task CreateTrainingPlanAsync_ReturnsInvalidRequestWhenSwimmingPoolIsNotFound_Negative()
    {
        // Arrange
        List<SwimmingPool> swimmingPoolsMock = new();

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        CreateTrainingPlanRequestModel requestMock = new()
        {
            Name = "Endurance Base Plan",
            SwimmingPoolId = 99,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .CreateTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.AddAsync(It.IsAny<TrainingPlan>()), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-CREATE-06")]
    [Property("Requirement", "REQ-TPS-CREATE-09")]
    public async Task CreateTrainingPlanAsync_ReturnsInvalidRequestWhenSwimmingPoolBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<SwimmingPool> swimmingPoolsMock = new()
        {
            new SwimmingPool
            {
                Id = 1,
                Name = "Other User Pool",
                Length = 50,
                Location = "Sofia",
                UserId = SecondUserId,
            },
        };

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        CreateTrainingPlanRequestModel requestMock = new()
        {
            Name = "Endurance Base Plan",
            SwimmingPoolId = 1,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .CreateTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.AddAsync(It.IsAny<TrainingPlan>()), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-CREATE-07")]
    [Property("Requirement", "REQ-TPS-CREATE-08")]
    [Property("Requirement", "REQ-TPS-CREATE-09")]
    public async Task CreateTrainingPlanAsync_ReturnsInvalidRequestWhenWorkoutIsInvalid_Negative()
    {
        // Arrange
        CreateTrainingPlanRequestModel requestMock = new()
        {
            Name = "Endurance Base Plan",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
            Workouts = new List<CreateWorkoutRequestModel>
            {
                new CreateWorkoutRequestModel
                {
                    Date = DateTime.Today.AddDays(10),
                    PlannedDistance = 5,
                    PlannedDuration = 45,
                },
            },
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .CreateTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.AddAsync(It.IsAny<TrainingPlan>()), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-GETEDIT-01")]
    [Property("Requirement", "REQ-TPS-GETEDIT-03")]
    public async Task GetTrainingPlanForEditAsync_ReturnsMappedTrainingPlan_Positive()
    {
        // Arrange
        TrainingPlan trainingPlanMock = new()
        {
            Id = 1,
            Title = "Endurance Base Plan",
            TrainingGoalId = 1,
            SwimmingPoolId = 1,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(14),
            UserId = FirstUserId,
            Workouts = new List<Workout>
            {
                new Workout
                {
                    Id = 1,
                    Date = DateTime.Today.AddDays(2),
                    PlannedDistance = 2000,
                    PlannedDuration = 45,
                    Notes = "Steady aerobic pace",
                    Status = WorkoutStatus.Planned,
                    TrainingPlanId = 1,
                },
            },
        };

        List<TrainingPlan> trainingPlansMock = new() { trainingPlanMock };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        EditTrainingPlanResponseModel expectedResult = new()
        {
            Id = trainingPlanMock.Id,
            Name = trainingPlanMock.Title,
            TrainingGoalId = trainingPlanMock.TrainingGoalId,
            StartDate = trainingPlanMock.StartDate,
            EndDate = trainingPlanMock.EndDate,
            SwimmingPoolId = trainingPlanMock.SwimmingPoolId,
            Workouts = trainingPlanMock.Workouts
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
        };

        // Act
        EditTrainingPlanResponseModel? actualResult = await _trainingPlanService
            .GetTrainingPlanForEditAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _trainingPlanRepositoryMock.Verify(tp => tp.AllAsNoTracking(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-GETEDIT-04")]
    public async Task GetTrainingPlanForEditAsync_ReturnsWorkoutsOrderedByDateThenId_Positive()
    {
        // Arrange
        DateTime today = DateTime.Today;
        List<TrainingPlan> trainingPlansMock = new()
        {
            new TrainingPlan
            {
                Id = 1,
                Title = "Plan",
                StartDate = today,
                EndDate = today.AddDays(10),
                UserId = FirstUserId,
                Workouts = new List<Workout>
                {
                    new Workout { Id = 3, Date = today.AddDays(2), PlannedDistance = 1000, PlannedDuration = 30, Status = WorkoutStatus.Planned },
                    new Workout { Id = 2, Date = today, PlannedDistance = 1000, PlannedDuration = 30, Status = WorkoutStatus.Planned },
                    new Workout { Id = 1, Date = today, PlannedDistance = 1000, PlannedDuration = 30, Status = WorkoutStatus.Planned },
                },
            },
        };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        // Act
        EditTrainingPlanResponseModel? actualResult = await _trainingPlanService
            .GetTrainingPlanForEditAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Not.Null);
        Assert.That(actualResult!.Workouts.Select(w => w.Id), Is.EqualTo(new[] { 1, 2, 3 }));
    }

    [Test]
    [Property("Requirement", "REQ-TPS-GETEDIT-02")]
    public async Task GetTrainingPlanForEditAsync_ReturnsNullWhenTrainingPlanNotFound_Negative()
    {
        // Arrange
        List<TrainingPlan> trainingPlansMock = new();

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        // Act
        EditTrainingPlanResponseModel? actualResult = await _trainingPlanService
            .GetTrainingPlanForEditAsync(99, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-GETEDIT-01")]
    [Property("Requirement", "REQ-TPS-GETEDIT-02")]
    public async Task GetTrainingPlanForEditAsync_ReturnsNullWhenTrainingPlanBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<TrainingPlan> trainingPlansMock = new()
        {
            new TrainingPlan
            {
                Id = 1,
                Title = "Other User Plan",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                UserId = SecondUserId,
            },
        };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        // Act
        EditTrainingPlanResponseModel? actualResult = await _trainingPlanService
            .GetTrainingPlanForEditAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-EDIT-03")]
    [Property("Requirement", "REQ-TPS-EDIT-08")]
    [Property("Requirement", "REQ-TPS-EDIT-09")]
    [Property("Requirement", "REQ-TPS-EDIT-10")]
    [Property("Requirement", "REQ-TPS-EDIT-11")]
    [Property("Requirement", "REQ-TPS-EDIT-12")]
    public async Task EditTrainingPlanAsync_ReturnsSuccessWhenRequestIsValid_Positive()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new()
        {
            new TrainingGoal
            {
                Id = 1,
                Title = "10km Monthly Goal",
                TargetDistance = 10000,
                StartDate = DateTime.Today.AddDays(-10),
                EndDate = DateTime.Today.AddDays(30),
                UserId = FirstUserId,
            },
        };

        List<SwimmingPool> swimmingPoolsMock = new()
        {
            new SwimmingPool
            {
                Id = 1,
                Name = "Spartak Olympic Pool",
                Length = 50,
                Location = "Sofia",
                UserId = FirstUserId,
            },
        };

        List<TrainingPlan> trainingPlansMock = new()
        {
            new TrainingPlan
            {
                Id = 1,
                Title = "Old Plan Title",
                TrainingGoalId = 1,
                SwimmingPoolId = 1,
                StartDate = DateTime.Today.AddDays(-5),
                EndDate = DateTime.Today.AddDays(14),
                UserId = FirstUserId,
                Workouts = new List<Workout>
                {
                    new Workout
                    {
                        Id = 1,
                        Date = DateTime.Today.AddDays(2),
                        PlannedDistance = 2000,
                        PlannedDuration = 45,
                        Status = WorkoutStatus.Planned,
                        TrainingPlanId = 1,
                    },
                    new Workout
                    {
                        Id = 2,
                        Date = DateTime.Today.AddDays(-5),
                        PlannedDistance = 1500,
                        PlannedDuration = 35,
                        Status = WorkoutStatus.Planned,
                        TrainingPlanId = 1,
                    },
                },
            },
        };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        _trainingPlanRepositoryMock
            .Setup(tp => tp.All())
            .Returns(trainingPlansMock.BuildMock());

        EditTrainingPlanRequestModel requestMock = new()
        {
            Id = 1,
            Name = "Updated Plan Title",
            TrainingGoalId = 1,
            SwimmingPoolId = 1,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(14),
            KeptWorkoutIds = new List<int> { 1 },
            NewWorkouts = new List<CreateWorkoutRequestModel>
            {
                new CreateWorkoutRequestModel
                {
                    Date = DateTime.Today.AddDays(5),
                    PlannedDistance = 2500,
                    PlannedDuration = 50,
                    Notes = "Threshold intervals",
                },
            },
        };

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .EditTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _trainingPlanRepositoryMock.Verify(tp => tp.All(), Times.Once);
        _workoutRepositoryMock.Verify(w => w.RemoveRange(It.IsAny<IEnumerable<Workout>>()), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-EDIT-01")]
    [Property("Requirement", "REQ-TPS-EDIT-02")]
    public async Task EditTrainingPlanAsync_ReturnsInvalidRequestWhenNameOrPeriodIsInvalid_Negative()
    {
        // Arrange
        EditTrainingPlanRequestModel requestMock = new()
        {
            Id = 1,
            Name = "Ab",
            StartDate = DateTime.Today.AddDays(7),
            EndDate = DateTime.Today,
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .EditTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.All(), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-EDIT-01")]
    [Property("Requirement", "REQ-TPS-EDIT-02")]
    public async Task EditTrainingPlanAsync_ReturnsInvalidRequestWhenTrainingGoalIsNotFound_Negative()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new();

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        EditTrainingPlanRequestModel requestMock = new()
        {
            Id = 1,
            Name = "Endurance Base Plan",
            TrainingGoalId = 99,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .EditTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.All(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-EDIT-01")]
    [Property("Requirement", "REQ-TPS-EDIT-02")]
    public async Task EditTrainingPlanAsync_ReturnsInvalidRequestWhenPlanPeriodIsOutsideGoalPeriod_Negative()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new()
        {
            new TrainingGoal
            {
                Id = 1,
                Title = "10km Monthly Goal",
                TargetDistance = 10000,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(10),
                UserId = FirstUserId,
            },
        };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        EditTrainingPlanRequestModel requestMock = new()
        {
            Id = 1,
            Name = "Endurance Base Plan",
            TrainingGoalId = 1,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(20),
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .EditTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.All(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-EDIT-01")]
    [Property("Requirement", "REQ-TPS-EDIT-02")]
    public async Task EditTrainingPlanAsync_ReturnsInvalidRequestWhenSwimmingPoolIsNotFound_Negative()
    {
        // Arrange
        List<SwimmingPool> swimmingPoolsMock = new();

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        EditTrainingPlanRequestModel requestMock = new()
        {
            Id = 1,
            Name = "Endurance Base Plan",
            SwimmingPoolId = 99,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .EditTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.All(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-EDIT-01")]
    [Property("Requirement", "REQ-TPS-EDIT-02")]
    public async Task EditTrainingPlanAsync_ReturnsInvalidRequestWhenNewWorkoutIsInvalid_Negative()
    {
        // Arrange
        EditTrainingPlanRequestModel requestMock = new()
        {
            Id = 1,
            Name = "Endurance Base Plan",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
            NewWorkouts = new List<CreateWorkoutRequestModel>
            {
                new CreateWorkoutRequestModel
                {
                    Date = DateTime.Today.AddDays(10),
                    PlannedDistance = 5,
                    PlannedDuration = 45,
                },
            },
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .EditTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.All(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-EDIT-03")]
    [Property("Requirement", "REQ-TPS-EDIT-04")]
    public async Task EditTrainingPlanAsync_ReturnsNotFoundWhenTrainingPlanDoesNotExist_Negative()
    {
        // Arrange
        List<TrainingPlan> trainingPlansMock = new();

        _trainingPlanRepositoryMock
            .Setup(tp => tp.All())
            .Returns(trainingPlansMock.BuildMock());

        EditTrainingPlanRequestModel requestMock = new()
        {
            Id = 99,
            Name = "Endurance Base Plan",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .EditTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _workoutRepositoryMock.Verify(w => w.RemoveRange(It.IsAny<IEnumerable<Workout>>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-EDIT-03")]
    [Property("Requirement", "REQ-TPS-EDIT-04")]
    public async Task EditTrainingPlanAsync_ReturnsNotFoundWhenTrainingPlanBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<TrainingPlan> trainingPlansMock = new()
        {
            new TrainingPlan
            {
                Id = 1,
                Title = "Other User Plan",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                UserId = SecondUserId,
            },
        };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.All())
            .Returns(trainingPlansMock.BuildMock());

        EditTrainingPlanRequestModel requestMock = new()
        {
            Id = 1,
            Name = "Endurance Base Plan",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .EditTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _workoutRepositoryMock.Verify(w => w.RemoveRange(It.IsAny<IEnumerable<Workout>>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-EDIT-05")]
    public async Task EditTrainingPlanAsync_ReturnsInvalidRequestWhenKeptWorkoutIdDoesNotBelongToPlan_Negative()
    {
        // Arrange
        List<TrainingPlan> trainingPlansMock = new()
        {
            new TrainingPlan
            {
                Id = 1,
                Title = "Endurance Base Plan",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                UserId = FirstUserId,
                Workouts = new List<Workout>
                {
                    new Workout
                    {
                        Id = 1,
                        Date = DateTime.Today.AddDays(2),
                        PlannedDistance = 2000,
                        PlannedDuration = 45,
                        Status = WorkoutStatus.Planned,
                        TrainingPlanId = 1,
                    },
                },
            },
        };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.All())
            .Returns(trainingPlansMock.BuildMock());

        EditTrainingPlanRequestModel requestMock = new()
        {
            Id = 1,
            Name = "Endurance Base Plan",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(14),
            KeptWorkoutIds = new List<int> { 99 },
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .EditTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _workoutRepositoryMock.Verify(w => w.RemoveRange(It.IsAny<IEnumerable<Workout>>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-EDIT-06")]
    [Property("Requirement", "REQ-TPS-EDIT-07")]
    public async Task EditTrainingPlanAsync_ReturnsInvalidRequestWhenKeptWorkoutFallsOutsideNewPeriod_Negative()
    {
        // Arrange
        List<TrainingPlan> trainingPlansMock = new()
        {
            new TrainingPlan
            {
                Id = 1,
                Title = "Endurance Base Plan",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                UserId = FirstUserId,
                Workouts = new List<Workout>
                {
                    new Workout
                    {
                        Id = 1,
                        Date = DateTime.Today.AddDays(12),
                        PlannedDistance = 2000,
                        PlannedDuration = 45,
                        Status = WorkoutStatus.Planned,
                        TrainingPlanId = 1,
                    },
                },
            },
        };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.All())
            .Returns(trainingPlansMock.BuildMock());

        EditTrainingPlanRequestModel requestMock = new()
        {
            Id = 1,
            Name = "Endurance Base Plan",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
            KeptWorkoutIds = new List<int> { 1 },
        };

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .EditTrainingPlanAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _workoutRepositoryMock.Verify(w => w.RemoveRange(It.IsAny<IEnumerable<Workout>>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-REM-01")]
    [Property("Requirement", "REQ-TPS-REM-03")]
    public async Task RemoveTrainingPlanAsync_RemovesTrainingPlanAndReturnsSuccess_Positive()
    {
        // Arrange
        TrainingPlan trainingPlanMock = new()
        {
            Id = 1,
            Title = "Endurance Base Plan",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(14),
            UserId = FirstUserId,
        };

        List<TrainingPlan> trainingPlansMock = new() { trainingPlanMock };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.All())
            .Returns(trainingPlansMock.BuildMock());

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .RemoveTrainingPlanAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _trainingPlanRepositoryMock.Verify(tp => tp.All(), Times.Once);
        _trainingPlanRepositoryMock.Verify(tp => tp.Remove(trainingPlanMock), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-REM-02")]
    public async Task RemoveTrainingPlanAsync_ReturnsNotFoundWhenTrainingPlanDoesNotExist_Negative()
    {
        // Arrange
        List<TrainingPlan> trainingPlansMock = new();

        _trainingPlanRepositoryMock
            .Setup(tp => tp.All())
            .Returns(trainingPlansMock.BuildMock());

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .RemoveTrainingPlanAsync(99, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.Remove(It.IsAny<TrainingPlan>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-REM-01")]
    [Property("Requirement", "REQ-TPS-REM-02")]
    public async Task RemoveTrainingPlanAsync_ReturnsNotFoundWhenTrainingPlanBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<TrainingPlan> trainingPlansMock = new()
        {
            new TrainingPlan
            {
                Id = 1,
                Title = "Other User Plan",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                UserId = SecondUserId,
            },
        };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.All())
            .Returns(trainingPlansMock.BuildMock());

        // Act
        ServiceResult actualResult = await _trainingPlanService
            .RemoveTrainingPlanAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.Remove(It.IsAny<TrainingPlan>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-DET-01")]
    [Property("Requirement", "REQ-TPS-DET-03")]
    [Property("Requirement", "REQ-TPS-DET-04")]
    public async Task GetTrainingPlanDetailsAsync_ReturnsMappedDetails_Positive()
    {
        // Arrange
        TrainingPlan trainingPlanMock = new()
        {
            Id = 1,
            Title = "Endurance Base Plan",
            TrainingGoalId = 1,
            TrainingGoal = new TrainingGoal
            {
                Id = 1,
                Title = "10km Monthly Goal",
                TargetDistance = 10000,
                StartDate = DateTime.Today.AddDays(-10),
                EndDate = DateTime.Today.AddDays(20),
                UserId = FirstUserId,
            },
            SwimmingPoolId = 1,
            SwimmingPool = new SwimmingPool
            {
                Id = 1,
                Name = "Spartak Olympic Pool",
                Length = 50,
                Location = "Sofia",
                UserId = FirstUserId,
            },
            StartDate = DateTime.Today.AddDays(-7),
            EndDate = DateTime.Today.AddDays(14),
            UserId = FirstUserId,
            Workouts = new List<Workout>
            {
                new Workout
                {
                    Id = 1,
                    Date = DateTime.Today.AddDays(-2),
                    PlannedDistance = 2000,
                    PlannedDuration = 45,
                    Notes = "Steady aerobic pace",
                    Status = WorkoutStatus.Completed,
                    TrainingPlanId = 1,
                    WorkoutResult = new WorkoutResult
                    {
                        Id = 1,
                        ActualDistance = 2100,
                        ActualDuration = 44,
                        CompletedOn = DateTime.Today.AddDays(-2),
                        Notes = "Felt strong",
                        SwimmingPoolId = 1,
                        SwimmingPool = new SwimmingPool
                        {
                            Id = 1,
                            Name = "Spartak Olympic Pool",
                            Length = 50,
                            Location = "Sofia",
                            UserId = FirstUserId,
                        },
                        WorkoutId = 1,
                    },
                },
                new Workout
                {
                    Id = 2,
                    Date = DateTime.Today.AddDays(2),
                    PlannedDistance = 2500,
                    PlannedDuration = 55,
                    Notes = "Threshold intervals",
                    Status = WorkoutStatus.Planned,
                    TrainingPlanId = 1,
                },
            },
        };

        List<TrainingPlan> trainingPlansMock = new() { trainingPlanMock };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        TrainingPlanDetailsResponseModel expectedResult = new()
        {
            Id = trainingPlanMock.Id,
            Name = trainingPlanMock.Title,
            TrainingGoal = new TrainingGoalResponseModel
            {
                Id = trainingPlanMock.TrainingGoal.Id,
                Title = trainingPlanMock.TrainingGoal.Title,
                TargetDistance = trainingPlanMock.TrainingGoal.TargetDistance,
                StartDate = trainingPlanMock.TrainingGoal.StartDate,
                EndDate = trainingPlanMock.TrainingGoal.EndDate,
            },
            SwimmingPool = new SwimmingPoolResponseModel
            {
                Id = trainingPlanMock.SwimmingPool.Id,
                Name = trainingPlanMock.SwimmingPool.Name,
                Length = trainingPlanMock.SwimmingPool.Length,
                Location = trainingPlanMock.SwimmingPool.Location,
            },
            StartDate = trainingPlanMock.StartDate,
            EndDate = trainingPlanMock.EndDate,
            Workouts = trainingPlanMock.Workouts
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
        };

        // Act
        TrainingPlanDetailsResponseModel? actualResult = await _trainingPlanService
            .GetTrainingPlanDetailsAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _trainingPlanRepositoryMock.Verify(tp => tp.AllAsNoTracking(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-DET-01")]
    [Property("Requirement", "REQ-TPS-DET-03")]
    public async Task GetTrainingPlanDetailsAsync_ReturnsMappedDetailsWhenOptionalFieldsAreNull_Positive()
    {
        // Arrange
        TrainingPlan trainingPlanMock = new()
        {
            Id = 1,
            Title = "Sprint Preparation",
            TrainingGoalId = null,
            TrainingGoal = null,
            SwimmingPoolId = null,
            SwimmingPool = null,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(14),
            UserId = FirstUserId,
            Workouts = new List<Workout>
            {
                new Workout
                {
                    Id = 1,
                    Date = DateTime.Today,
                    PlannedDistance = 1500,
                    PlannedDuration = 35,
                    Status = WorkoutStatus.Completed,
                    TrainingPlanId = 1,
                    WorkoutResult = new WorkoutResult
                    {
                        Id = 1,
                        ActualDistance = 1500,
                        ActualDuration = 34,
                        CompletedOn = DateTime.Today,
                        SwimmingPoolId = null,
                        SwimmingPool = null,
                        WorkoutId = 1,
                    },
                },
            },
        };

        List<TrainingPlan> trainingPlansMock = new() { trainingPlanMock };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        TrainingPlanDetailsResponseModel expectedResult = new()
        {
            Id = trainingPlanMock.Id,
            Name = trainingPlanMock.Title,
            TrainingGoal = null,
            SwimmingPool = null,
            StartDate = trainingPlanMock.StartDate,
            EndDate = trainingPlanMock.EndDate,
            Workouts = trainingPlanMock.Workouts
                .Select(w => new WorkoutResponseModel
                {
                    Id = w.Id,
                    Date = w.Date,
                    PlannedDistance = w.PlannedDistance,
                    PlannedDuration = w.PlannedDuration,
                    Notes = w.Notes,
                    Status = w.Status,
                    Result = new WorkoutResultResponseModel
                    {
                        ActualDistance = w.WorkoutResult!.ActualDistance,
                        ActualDuration = w.WorkoutResult.ActualDuration,
                        CompletedAt = w.WorkoutResult.CompletedOn,
                        Notes = w.WorkoutResult.Notes,
                        SwimmingPoolId = w.WorkoutResult.SwimmingPoolId,
                        SwimmingPool = null,
                    },
                })
                .ToArray(),
        };

        // Act
        TrainingPlanDetailsResponseModel? actualResult = await _trainingPlanService
            .GetTrainingPlanDetailsAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());
    }

    [Test]
    [Property("Requirement", "REQ-TPS-DET-05")]
    public async Task GetTrainingPlanDetailsAsync_ReturnsWorkoutsOrderedByDateThenId_Positive()
    {
        // Arrange
        DateTime today = DateTime.Today;
        List<TrainingPlan> trainingPlansMock = new()
        {
            new TrainingPlan
            {
                Id = 1,
                Title = "Plan",
                StartDate = today,
                EndDate = today.AddDays(10),
                UserId = FirstUserId,
                Workouts = new List<Workout>
                {
                    new Workout { Id = 3, Date = today.AddDays(2), PlannedDistance = 1000, PlannedDuration = 30, Status = WorkoutStatus.Planned },
                    new Workout { Id = 2, Date = today, PlannedDistance = 1000, PlannedDuration = 30, Status = WorkoutStatus.Planned },
                    new Workout { Id = 1, Date = today, PlannedDistance = 1000, PlannedDuration = 30, Status = WorkoutStatus.Planned },
                },
            },
        };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        // Act
        TrainingPlanDetailsResponseModel? actualResult = await _trainingPlanService
            .GetTrainingPlanDetailsAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Not.Null);
        Assert.That(actualResult!.Workouts.Select(w => w.Id), Is.EqualTo(new[] { 1, 2, 3 }));
    }

    [Test]
    [Property("Requirement", "REQ-TPS-DET-02")]
    public async Task GetTrainingPlanDetailsAsync_ReturnsNullWhenTrainingPlanDoesNotExist_Negative()
    {
        // Arrange
        List<TrainingPlan> trainingPlansMock = new();

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        // Act
        TrainingPlanDetailsResponseModel? actualResult = await _trainingPlanService
            .GetTrainingPlanDetailsAsync(99, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-TPS-DET-01")]
    [Property("Requirement", "REQ-TPS-DET-02")]
    public async Task GetTrainingPlanDetailsAsync_ReturnsNullWhenTrainingPlanBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<TrainingPlan> trainingPlansMock = new()
        {
            new TrainingPlan
            {
                Id = 1,
                Title = "Other User Plan",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                UserId = SecondUserId,
            },
        };

        _trainingPlanRepositoryMock
            .Setup(tp => tp.AllAsNoTracking())
            .Returns(trainingPlansMock.BuildMock());

        // Act
        TrainingPlanDetailsResponseModel? actualResult = await _trainingPlanService
            .GetTrainingPlanDetailsAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }
}
