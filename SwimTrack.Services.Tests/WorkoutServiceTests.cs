using MockQueryable;
using Moq;

using SwimTrack.Data.Contracts;
using SwimTrack.Data.Models;
using SwimTrack.Data.Repository.Contracts;
using SwimTrack.Services.Common.Results;
using SwimTrack.Services.Contracts;
using SwimTrack.Services.DTOs.Workout.Request;
using SwimTrack.Services.DTOs.Workout.Response;
using SwimTrack.Services.DTOs.WorkoutResult.Request;
using SwimTrack.Services.DTOs.WorkoutResult.Response;
using SwimTrack.Shared.Enums;

namespace SwimTrack.Services.Tests;

[TestFixture]
public class WorkoutServiceTests
{
    private const string FirstUserId = "a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d";
    private const string SecondUserId = "b2c3d4e5-f6a7-4b8c-9d0e-1f2a3b4c5d6e";

    private Mock<IWorkoutRepository> _workoutRepositoryMock = null!;
    private Mock<IWorkoutResultRepository> _workoutResultRepositoryMock = null!;
    private Mock<ISwimmingPoolRepository> _swimmingPoolRepositoryMock = null!;
    private Mock<IUnitOfWork> _unitOfWorkMock = null!;

    private IWorkoutService _workoutService = null!;

    [SetUp]
    public void SetUp()
    {
        _workoutRepositoryMock = new();
        _workoutResultRepositoryMock = new();
        _swimmingPoolRepositoryMock = new();
        _unitOfWorkMock = new();

        _workoutService = new WorkoutService(
            _workoutRepositoryMock.Object,
            _workoutResultRepositoryMock.Object,
            _swimmingPoolRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    [Test]
    [Property("Requirement", "REQ-WS-GETEDIT-01")]
    [Property("Requirement", "REQ-WS-GETEDIT-03")]
    public async Task GetWorkoutForEditAsync_ReturnsMappedWorkout_Positive()
    {
        // Arrange
        Workout workoutMock = new()
        {
            Id = 1,
            Date = DateTime.Today.AddDays(2),
            PlannedDistance = 2000,
            PlannedDuration = 45,
            Notes = "Steady aerobic pace",
            Status = WorkoutStatus.Planned,
            TrainingPlanId = 1,
            TrainingPlan = new TrainingPlan
            {
                Id = 1,
                Title = "Endurance Base Plan",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                UserId = FirstUserId,
            },
        };

        List<Workout> workoutsMock = new() { workoutMock };

        _workoutRepositoryMock
            .Setup(w => w.AllAsNoTracking())
            .Returns(workoutsMock.BuildMock());

        EditWorkoutResponseModel expectedResult = new()
        {
            Id = workoutMock.Id,
            Date = workoutMock.Date,
            PlannedDistance = workoutMock.PlannedDistance,
            PlannedDuration = workoutMock.PlannedDuration,
            Notes = workoutMock.Notes,
            Status = workoutMock.Status,
        };

        // Act
        EditWorkoutResponseModel? actualResult = await _workoutService
            .GetWorkoutForEditAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _workoutRepositoryMock.Verify(w => w.AllAsNoTracking(), Times.Once);
        _workoutRepositoryMock.Verify(w => w.All(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-GETEDIT-02")]
    public async Task GetWorkoutForEditAsync_ReturnsNullWhenWorkoutDoesNotExist_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new();

        _workoutRepositoryMock
            .Setup(w => w.AllAsNoTracking())
            .Returns(workoutsMock.BuildMock());

        // Act
        EditWorkoutResponseModel? actualResult = await _workoutService
            .GetWorkoutForEditAsync(99, 1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-WS-GETEDIT-01")]
    [Property("Requirement", "REQ-WS-GETEDIT-02")]
    public async Task GetWorkoutForEditAsync_ReturnsNullWhenWorkoutBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 1500,
                PlannedDuration = 35,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Other User Plan",
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today.AddDays(14),
                    UserId = SecondUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.AllAsNoTracking())
            .Returns(workoutsMock.BuildMock());

        // Act
        EditWorkoutResponseModel? actualResult = await _workoutService
            .GetWorkoutForEditAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-WS-GETEDIT-01")]
    [Property("Requirement", "REQ-WS-GETEDIT-02")]
    public async Task GetWorkoutForEditAsync_ReturnsNullWhenWorkoutBelongsToAnotherTrainingPlan_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 1500,
                PlannedDuration = 35,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 2,
                TrainingPlan = new TrainingPlan
                {
                    Id = 2,
                    Title = "Second Plan",
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today.AddDays(14),
                    UserId = FirstUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.AllAsNoTracking())
            .Returns(workoutsMock.BuildMock());

        // Act
        EditWorkoutResponseModel? actualResult = await _workoutService
            .GetWorkoutForEditAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-WS-EDIT-02")]
    [Property("Requirement", "REQ-WS-EDIT-04")]
    [Property("Requirement", "REQ-WS-EDIT-07")]
    [Property("Requirement", "REQ-WS-EDIT-09")]
    public async Task EditWorkoutAsync_UpdatesAllFieldsAndReturnsSuccessWhenWorkoutIsPlanned_Positive()
    {
        // Arrange
        Workout workoutMock = new()
        {
            Id = 1,
            Date = DateTime.Today.AddDays(1),
            PlannedDistance = 1500,
            PlannedDuration = 35,
            Notes = "Old notes",
            Status = WorkoutStatus.Planned,
            TrainingPlanId = 1,
            TrainingPlan = new TrainingPlan
            {
                Id = 1,
                Title = "Endurance Base Plan",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                UserId = FirstUserId,
            },
        };

        List<Workout> workoutsMock = new() { workoutMock };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        EditWorkoutRequestModel requestMock = new()
        {
            Id = 1,
            Date = DateTime.Today.AddDays(3),
            PlannedDistance = 2500,
            PlannedDuration = 55,
            Notes = "Updated notes",
        };

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _workoutService
            .EditWorkoutAsync(1, requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());
        Assert.That(workoutMock.PlannedDistance, Is.EqualTo(requestMock.PlannedDistance));

        _workoutRepositoryMock.Verify(w => w.All(), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-WS-EDIT-05")]
    [Property("Requirement", "REQ-WS-EDIT-08")]
    [Property("Requirement", "REQ-WS-EDIT-09")]
    public async Task EditWorkoutAsync_UpdatesOnlyNotesAndReturnsSuccessWhenWorkoutIsNotPlanned_Positive()
    {
        // Arrange
        DateTime originalDate = DateTime.Today.AddDays(-2);

        Workout workoutMock = new()
        {
            Id = 1,
            Date = originalDate,
            PlannedDistance = 2000,
            PlannedDuration = 45,
            Notes = "Old notes",
            Status = WorkoutStatus.Completed,
            TrainingPlanId = 1,
            TrainingPlan = new TrainingPlan
            {
                Id = 1,
                Title = "Endurance Base Plan",
                StartDate = DateTime.Today.AddDays(-7),
                EndDate = DateTime.Today.AddDays(7),
                UserId = FirstUserId,
            },
        };

        List<Workout> workoutsMock = new() { workoutMock };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        EditWorkoutRequestModel requestMock = new()
        {
            Id = 1,
            Date = DateTime.Today.AddDays(30),
            PlannedDistance = 3000,
            PlannedDuration = 60,
            Notes = "Updated notes",
        };

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _workoutService
            .EditWorkoutAsync(1, requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());
        Assert.That(workoutMock.Date, Is.EqualTo(originalDate));
        Assert.That(workoutMock.PlannedDistance, Is.EqualTo(2000));
        Assert.That(workoutMock.Notes, Is.EqualTo("Updated notes"));

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-WS-EDIT-02")]
    [Property("Requirement", "REQ-WS-EDIT-03")]
    public async Task EditWorkoutAsync_ReturnsNotFoundWhenWorkoutDoesNotExist_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new();

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        EditWorkoutRequestModel requestMock = new()
        {
            Id = 99,
            Date = DateTime.Today,
            PlannedDistance = 5,
            PlannedDuration = 45,
        };

        // Act
        ServiceResult actualResult = await _workoutService
            .EditWorkoutAsync(1, requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-EDIT-02")]
    [Property("Requirement", "REQ-WS-EDIT-03")]
    public async Task EditWorkoutAsync_ReturnsNotFoundWhenWorkoutBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Other User Plan",
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today.AddDays(14),
                    UserId = SecondUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        EditWorkoutRequestModel requestMock = new()
        {
            Id = 1,
            Date = DateTime.Today,
            PlannedDistance = 2500,
            PlannedDuration = 50,
        };

        // Act
        ServiceResult actualResult = await _workoutService
            .EditWorkoutAsync(1, requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-EDIT-02")]
    [Property("Requirement", "REQ-WS-EDIT-03")]
    public async Task EditWorkoutAsync_ReturnsNotFoundWhenWorkoutBelongsToAnotherTrainingPlan_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 2,
                TrainingPlan = new TrainingPlan
                {
                    Id = 2,
                    Title = "Second Plan",
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today.AddDays(14),
                    UserId = FirstUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        EditWorkoutRequestModel requestMock = new()
        {
            Id = 1,
            Date = DateTime.Today,
            PlannedDistance = 2500,
            PlannedDuration = 50,
        };

        // Act
        ServiceResult actualResult = await _workoutService
            .EditWorkoutAsync(1, requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-EDIT-01")]
    [Property("Requirement", "REQ-WS-EDIT-04")]
    [Property("Requirement", "REQ-WS-EDIT-06")]
    public async Task EditWorkoutAsync_ReturnsInvalidRequestWhenPlannedWorkoutRequestOrDateIsInvalid_Negative()
    {
        // Arrange
        Workout workoutMock = new()
        {
            Id = 1,
            Date = DateTime.Today,
            PlannedDistance = 2000,
            PlannedDuration = 45,
            Status = WorkoutStatus.Planned,
            TrainingPlanId = 1,
            TrainingPlan = new TrainingPlan
            {
                Id = 1,
                Title = "Endurance Base Plan",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(7),
                UserId = FirstUserId,
            },
        };

        List<Workout> workoutsMock = new() { workoutMock };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        EditWorkoutRequestModel requestMock = new()
        {
            Id = 1,
            Date = DateTime.Today.AddDays(20),
            PlannedDistance = 5,
            PlannedDuration = 45,
        };

        // Act
        ServiceResult actualResult = await _workoutService
            .EditWorkoutAsync(1, requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-GETCOMP-01")]
    [Property("Requirement", "REQ-WS-GETCOMP-03")]
    [Property("Requirement", "REQ-WS-GETCOMP-04")]
    public async Task GetWorkoutForCompletionAsync_ReturnsMappedWorkoutResult_Positive()
    {
        // Arrange
        Workout workoutMock = new()
        {
            Id = 1,
            Date = DateTime.Today,
            PlannedDistance = 2000,
            PlannedDuration = 45,
            Notes = "Steady aerobic pace",
            Status = WorkoutStatus.Planned,
            TrainingPlanId = 1,
            TrainingPlan = new TrainingPlan
            {
                Id = 1,
                Title = "Endurance Base Plan",
                StartDate = DateTime.Today.AddDays(-7),
                EndDate = DateTime.Today.AddDays(7),
                SwimmingPoolId = 1,
                UserId = FirstUserId,
            },
        };

        List<Workout> workoutsMock = new() { workoutMock };

        _workoutRepositoryMock
            .Setup(w => w.AllAsNoTracking())
            .Returns(workoutsMock.BuildMock());

        WorkoutResultResponseModel expectedResult = new()
        {
            ActualDistance = workoutMock.PlannedDistance,
            ActualDuration = workoutMock.PlannedDuration,
            CompletedAt = workoutMock.Date,
            Notes = workoutMock.Notes,
            SwimmingPoolId = workoutMock.TrainingPlan.SwimmingPoolId,
            SwimmingPool = null,
        };

        // Act
        WorkoutResultResponseModel? actualResult = await _workoutService
            .GetWorkoutForCompletionAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _workoutRepositoryMock.Verify(w => w.AllAsNoTracking(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-WS-GETCOMP-02")]
    public async Task GetWorkoutForCompletionAsync_ReturnsNullWhenWorkoutDoesNotExist_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new();

        _workoutRepositoryMock
            .Setup(w => w.AllAsNoTracking())
            .Returns(workoutsMock.BuildMock());

        // Act
        WorkoutResultResponseModel? actualResult = await _workoutService
            .GetWorkoutForCompletionAsync(99, 1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-WS-GETCOMP-01")]
    [Property("Requirement", "REQ-WS-GETCOMP-02")]
    public async Task GetWorkoutForCompletionAsync_ReturnsNullWhenWorkoutBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Other User Plan",
                    StartDate = DateTime.Today.AddDays(-7),
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = SecondUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.AllAsNoTracking())
            .Returns(workoutsMock.BuildMock());

        // Act
        WorkoutResultResponseModel? actualResult = await _workoutService
            .GetWorkoutForCompletionAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-WS-GETCOMP-01")]
    [Property("Requirement", "REQ-WS-GETCOMP-02")]
    public async Task GetWorkoutForCompletionAsync_ReturnsNullWhenWorkoutBelongsToAnotherTrainingPlan_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 2,
                TrainingPlan = new TrainingPlan
                {
                    Id = 2,
                    Title = "Second Plan",
                    StartDate = DateTime.Today.AddDays(-7),
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = FirstUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.AllAsNoTracking())
            .Returns(workoutsMock.BuildMock());

        // Act
        WorkoutResultResponseModel? actualResult = await _workoutService
            .GetWorkoutForCompletionAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-WS-GETCOMP-03")]
    public async Task GetWorkoutForCompletionAsync_ReturnsNullWhenWorkoutIsNotPlanned_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Completed,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Endurance Base Plan",
                    StartDate = DateTime.Today.AddDays(-7),
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = FirstUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.AllAsNoTracking())
            .Returns(workoutsMock.BuildMock());

        // Act
        WorkoutResultResponseModel? actualResult = await _workoutService
            .GetWorkoutForCompletionAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-WS-GETCOMP-03")]
    public async Task GetWorkoutForCompletionAsync_ReturnsNullWhenWorkoutDateIsInFuture_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today.AddDays(1),
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Endurance Base Plan",
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = FirstUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.AllAsNoTracking())
            .Returns(workoutsMock.BuildMock());

        // Act
        WorkoutResultResponseModel? actualResult = await _workoutService
            .GetWorkoutForCompletionAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-WS-COMP-02")]
    [Property("Requirement", "REQ-WS-COMP-06")]
    [Property("Requirement", "REQ-WS-COMP-07")]
    [Property("Requirement", "REQ-WS-COMP-09")]
    public async Task CompleteWorkoutAsync_CompletesWorkoutAndReturnsSuccessWhenRequestIsValid_Positive()
    {
        // Arrange
        Workout workoutMock = new()
        {
            Id = 1,
            Date = DateTime.Today.AddDays(-1),
            PlannedDistance = 2000,
            PlannedDuration = 45,
            Status = WorkoutStatus.Planned,
            TrainingPlanId = 1,
            TrainingPlan = new TrainingPlan
            {
                Id = 1,
                Title = "Endurance Base Plan",
                StartDate = DateTime.Today.AddDays(-7),
                EndDate = DateTime.Today.AddDays(7),
                UserId = FirstUserId,
            },
        };

        List<Workout> workoutsMock = new() { workoutMock };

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

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        CreateWorkoutResultRequestModel requestMock = new()
        {
            ActualDistance = 2100,
            ActualDuration = 44,
            CompletedAt = DateTime.Today,
            Notes = "Felt strong",
            SwimmingPoolId = 1,
        };

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _workoutService
            .CompleteWorkoutAsync(1, 1, requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());
        Assert.That(workoutMock.Status, Is.EqualTo(WorkoutStatus.Completed));

        _workoutResultRepositoryMock.Verify(wr => wr.Add(It.IsAny<WorkoutResult>()), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-WS-COMP-02")]
    [Property("Requirement", "REQ-WS-COMP-03")]
    public async Task CompleteWorkoutAsync_ReturnsNotFoundWhenWorkoutDoesNotExist_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new();

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        CreateWorkoutResultRequestModel requestMock = new()
        {
            ActualDistance = 2000,
            ActualDuration = 45,
            CompletedAt = DateTime.Today,
        };

        // Act
        ServiceResult actualResult = await _workoutService
            .CompleteWorkoutAsync(99, 1, requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _workoutResultRepositoryMock.Verify(wr => wr.Add(It.IsAny<WorkoutResult>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-COMP-02")]
    [Property("Requirement", "REQ-WS-COMP-03")]
    public async Task CompleteWorkoutAsync_ReturnsNotFoundWhenWorkoutBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Other User Plan",
                    StartDate = DateTime.Today.AddDays(-7),
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = SecondUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        CreateWorkoutResultRequestModel requestMock = new()
        {
            ActualDistance = 2000,
            ActualDuration = 45,
            CompletedAt = DateTime.Today,
        };

        // Act
        ServiceResult actualResult = await _workoutService
            .CompleteWorkoutAsync(1, 1, requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _workoutResultRepositoryMock.Verify(wr => wr.Add(It.IsAny<WorkoutResult>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-COMP-02")]
    [Property("Requirement", "REQ-WS-COMP-03")]
    public async Task CompleteWorkoutAsync_ReturnsNotFoundWhenWorkoutBelongsToAnotherTrainingPlan_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 2,
                TrainingPlan = new TrainingPlan
                {
                    Id = 2,
                    Title = "Second Plan",
                    StartDate = DateTime.Today.AddDays(-7),
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = FirstUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        CreateWorkoutResultRequestModel requestMock = new()
        {
            ActualDistance = 2000,
            ActualDuration = 45,
            CompletedAt = DateTime.Today,
        };

        // Act
        ServiceResult actualResult = await _workoutService
            .CompleteWorkoutAsync(1, 1, requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _workoutResultRepositoryMock.Verify(wr => wr.Add(It.IsAny<WorkoutResult>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-COMP-04")]
    public async Task CompleteWorkoutAsync_ReturnsInvalidOperationWhenWorkoutIsNotPlanned_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Skipped,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Endurance Base Plan",
                    StartDate = DateTime.Today.AddDays(-7),
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = FirstUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        CreateWorkoutResultRequestModel requestMock = new()
        {
            ActualDistance = 2000,
            ActualDuration = 45,
            CompletedAt = DateTime.Today,
        };

        // Act
        ServiceResult actualResult = await _workoutService
            .CompleteWorkoutAsync(1, 1, requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidOperation));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _workoutResultRepositoryMock.Verify(wr => wr.Add(It.IsAny<WorkoutResult>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-COMP-05")]
    public async Task CompleteWorkoutAsync_ReturnsInvalidOperationWhenWorkoutDateIsInFuture_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today.AddDays(1),
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Endurance Base Plan",
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = FirstUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        CreateWorkoutResultRequestModel requestMock = new()
        {
            ActualDistance = 2000,
            ActualDuration = 45,
            CompletedAt = DateTime.Today,
        };

        // Act
        ServiceResult actualResult = await _workoutService
            .CompleteWorkoutAsync(1, 1, requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidOperation));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _workoutResultRepositoryMock.Verify(wr => wr.Add(It.IsAny<WorkoutResult>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-COMP-01")]
    [Property("Requirement", "REQ-WS-COMP-06")]
    [Property("Requirement", "REQ-WS-COMP-07")]
    [Property("Requirement", "REQ-WS-COMP-08")]
    public async Task CompleteWorkoutAsync_ReturnsInvalidRequestWhenValidationFails_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Endurance Base Plan",
                    StartDate = DateTime.Today.AddDays(-7),
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = FirstUserId,
                },
            },
        };

        List<SwimmingPool> swimmingPoolsMock = new();

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        CreateWorkoutResultRequestModel requestMock = new()
        {
            ActualDistance = 5,
            ActualDuration = 45,
            CompletedAt = DateTime.Today.AddDays(-2),
            SwimmingPoolId = 99,
        };

        // Act
        ServiceResult actualResult = await _workoutService
            .CompleteWorkoutAsync(1, 1, requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _workoutResultRepositoryMock.Verify(wr => wr.Add(It.IsAny<WorkoutResult>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-SKIP-01")]
    [Property("Requirement", "REQ-WS-SKIP-04")]
    [Property("Requirement", "REQ-WS-SKIP-05")]
    public async Task SkipWorkoutAsync_SkipsPlannedWorkoutAndReturnsSuccess_Positive()
    {
        // Arrange
        Workout workoutMock = new()
        {
            Id = 1,
            Date = DateTime.Today,
            PlannedDistance = 2000,
            PlannedDuration = 45,
            Status = WorkoutStatus.Planned,
            TrainingPlanId = 1,
            TrainingPlan = new TrainingPlan
            {
                Id = 1,
                Title = "Endurance Base Plan",
                StartDate = DateTime.Today.AddDays(-7),
                EndDate = DateTime.Today.AddDays(7),
                UserId = FirstUserId,
            },
        };

        List<Workout> workoutsMock = new() { workoutMock };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _workoutService
            .SkipWorkoutAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());
        Assert.That(workoutMock.Status, Is.EqualTo(WorkoutStatus.Skipped));

        _workoutRepositoryMock.Verify(w => w.All(), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-WS-SKIP-02")]
    public async Task SkipWorkoutAsync_ReturnsNotFoundWhenWorkoutDoesNotExist_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new();

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        // Act
        ServiceResult actualResult = await _workoutService
            .SkipWorkoutAsync(99, 1, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-SKIP-01")]
    [Property("Requirement", "REQ-WS-SKIP-02")]
    public async Task SkipWorkoutAsync_ReturnsNotFoundWhenWorkoutBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Other User Plan",
                    StartDate = DateTime.Today.AddDays(-7),
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = SecondUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        // Act
        ServiceResult actualResult = await _workoutService
            .SkipWorkoutAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-SKIP-01")]
    [Property("Requirement", "REQ-WS-SKIP-02")]
    public async Task SkipWorkoutAsync_ReturnsNotFoundWhenWorkoutBelongsToAnotherTrainingPlan_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 2,
                TrainingPlan = new TrainingPlan
                {
                    Id = 2,
                    Title = "Second Plan",
                    StartDate = DateTime.Today.AddDays(-7),
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = FirstUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        // Act
        ServiceResult actualResult = await _workoutService
            .SkipWorkoutAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-SKIP-03")]
    public async Task SkipWorkoutAsync_ReturnsInvalidOperationWhenWorkoutIsNotPlanned_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Completed,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Endurance Base Plan",
                    StartDate = DateTime.Today.AddDays(-7),
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = FirstUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        // Act
        ServiceResult actualResult = await _workoutService
            .SkipWorkoutAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidOperation));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-SKIP-04")]
    public async Task SkipWorkoutAsync_ReturnsInvalidOperationWhenWorkoutDateIsInFuture_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today.AddDays(1),
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Endurance Base Plan",
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = FirstUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        // Act
        ServiceResult actualResult = await _workoutService
            .SkipWorkoutAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidOperation));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-PLANAGAIN-01")]
    [Property("Requirement", "REQ-WS-PLANAGAIN-04")]
    public async Task PlanAgainWorkoutAsync_SetsStatusToPlannedAndReturnsSuccessWhenWorkoutIsSkipped_Positive()
    {
        // Arrange
        Workout workoutMock = new()
        {
            Id = 1,
            Date = DateTime.Today.AddDays(-2),
            PlannedDistance = 2000,
            PlannedDuration = 45,
            Status = WorkoutStatus.Skipped,
            TrainingPlanId = 1,
            TrainingPlan = new TrainingPlan
            {
                Id = 1,
                Title = "Endurance Base Plan",
                StartDate = DateTime.Today.AddDays(-7),
                EndDate = DateTime.Today.AddDays(7),
                UserId = FirstUserId,
            },
        };

        List<Workout> workoutsMock = new() { workoutMock };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _workoutService
            .PlanAgainWorkoutAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());
        Assert.That(workoutMock.Status, Is.EqualTo(WorkoutStatus.Planned));

        _workoutRepositoryMock.Verify(w => w.All(), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-WS-PLANAGAIN-02")]
    public async Task PlanAgainWorkoutAsync_ReturnsNotFoundWhenWorkoutDoesNotExist_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new();

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        // Act
        ServiceResult actualResult = await _workoutService
            .PlanAgainWorkoutAsync(99, 1, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-PLANAGAIN-01")]
    [Property("Requirement", "REQ-WS-PLANAGAIN-02")]
    public async Task PlanAgainWorkoutAsync_ReturnsNotFoundWhenWorkoutBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Skipped,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Other User Plan",
                    StartDate = DateTime.Today.AddDays(-7),
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = SecondUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        // Act
        ServiceResult actualResult = await _workoutService
            .PlanAgainWorkoutAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-PLANAGAIN-01")]
    [Property("Requirement", "REQ-WS-PLANAGAIN-02")]
    public async Task PlanAgainWorkoutAsync_ReturnsNotFoundWhenWorkoutBelongsToAnotherTrainingPlan_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Skipped,
                TrainingPlanId = 2,
                TrainingPlan = new TrainingPlan
                {
                    Id = 2,
                    Title = "Second Plan",
                    StartDate = DateTime.Today.AddDays(-7),
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = FirstUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        // Act
        ServiceResult actualResult = await _workoutService
            .PlanAgainWorkoutAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-WS-PLANAGAIN-03")]
    public async Task PlanAgainWorkoutAsync_ReturnsInvalidOperationWhenWorkoutIsNotSkipped_Negative()
    {
        // Arrange
        List<Workout> workoutsMock = new()
        {
            new Workout
            {
                Id = 1,
                Date = DateTime.Today,
                PlannedDistance = 2000,
                PlannedDuration = 45,
                Status = WorkoutStatus.Planned,
                TrainingPlanId = 1,
                TrainingPlan = new TrainingPlan
                {
                    Id = 1,
                    Title = "Endurance Base Plan",
                    StartDate = DateTime.Today.AddDays(-7),
                    EndDate = DateTime.Today.AddDays(7),
                    UserId = FirstUserId,
                },
            },
        };

        _workoutRepositoryMock
            .Setup(w => w.All())
            .Returns(workoutsMock.BuildMock());

        // Act
        ServiceResult actualResult = await _workoutService
            .PlanAgainWorkoutAsync(1, 1, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidOperation));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }
}
