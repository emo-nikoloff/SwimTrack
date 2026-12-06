using MockQueryable;
using Moq;

using SwimTrack.Data.Contracts;
using SwimTrack.Data.Models;
using SwimTrack.Data.Repository.Contracts;
using SwimTrack.Services.Common.Results;
using SwimTrack.Services.Contracts;
using SwimTrack.Services.DTOs.TrainingGoal.Request;
using SwimTrack.Services.DTOs.TrainingGoal.Response;

namespace SwimTrack.Services.Tests;

[TestFixture]
public class TrainingGoalServiceTests
{
    private const string FirstUserId = "a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d";
    private const string SecondUserId = "b2c3d4e5-f6a7-4b8c-9d0e-1f2a3b4c5d6e";

    private Mock<ITrainingGoalRepository> _trainingGoalRepositoryMock = null!;
    private Mock<ITrainingPlanRepository> _trainingPlanRepositoryMock = null!;
    private Mock<IUnitOfWork> _unitOfWorkMock = null!;

    private ITrainingGoalService _trainingGoalService = null!;

    [SetUp]
    public void SetUp()
    {
        _trainingGoalRepositoryMock = new();
        _trainingPlanRepositoryMock = new();
        _unitOfWorkMock = new();

        _trainingGoalService = new TrainingGoalService(
            _trainingGoalRepositoryMock.Object,
            _trainingPlanRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-CREATE-02")]
    [Property("Requirement", "REQ-TGS-CREATE-04")]
    [Property("Requirement", "REQ-TGS-CREATE-05")]
    public async Task CreateTrainingGoalAsync_ReturnsSuccessWhenRequestIsValid_Positive()
    {
        // Arrange
        CreateTrainingGoalRequestModel requestMock = new()
        {
            Title = "10km Monthly Goal",
            TargetDistance = 10000,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
        };

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _trainingGoalService
            .CreateTrainingGoalAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _trainingGoalRepositoryMock.Verify(tg => tg.AddAsync(It.IsAny<TrainingGoal>()), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-CREATE-01")]
    [Property("Requirement", "REQ-TGS-CREATE-02")]
    [Property("Requirement", "REQ-TGS-CREATE-03")]
    public async Task CreateTrainingGoalAsync_ReturnsInvalidRequestWhenRequestOrPeriodIsInvalid_Negative()
    {
        // Arrange
        CreateTrainingGoalRequestModel requestMock = new()
        {
            Title = "Ab",
            TargetDistance = 10,
            StartDate = DateTime.Today.AddDays(10),
            EndDate = DateTime.Today,
        };

        // Act
        ServiceResult actualResult = await _trainingGoalService
            .CreateTrainingGoalAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingGoalRepositoryMock.Verify(tg => tg.AddAsync(It.IsAny<TrainingGoal>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-GETEDIT-01")]
    [Property("Requirement", "REQ-TGS-GETEDIT-03")]
    public async Task GetTrainingGoalForEditAsync_ReturnsMappedTrainingGoal_Positive()
    {
        // Arrange
        TrainingGoal trainingGoalMock = new()
        {
            Id = 1,
            Title = "10km Monthly Goal",
            TargetDistance = 10000,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            UserId = FirstUserId,
        };

        List<TrainingGoal> trainingGoalsMock = new() { trainingGoalMock };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        EditTrainingGoalResponseModel expectedResult = new()
        {
            Id = trainingGoalMock.Id,
            Title = trainingGoalMock.Title,
            TargetDistance = trainingGoalMock.TargetDistance,
            StartDate = trainingGoalMock.StartDate,
            EndDate = trainingGoalMock.EndDate,
        };

        // Act
        EditTrainingGoalResponseModel? actualResult = await _trainingGoalService
            .GetTrainingGoalForEditAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _trainingGoalRepositoryMock.Verify(tg => tg.AllAsNoTracking(), Times.Once);
        _trainingGoalRepositoryMock.Verify(tg => tg.All(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-GETEDIT-02")]
    public async Task GetTrainingGoalForEditAsync_ReturnsNullWhenTrainingGoalDoesNotExist_Negative()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new();

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        // Act
        EditTrainingGoalResponseModel? actualResult = await _trainingGoalService
            .GetTrainingGoalForEditAsync(99, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-GETEDIT-01")]
    [Property("Requirement", "REQ-TGS-GETEDIT-02")]
    public async Task GetTrainingGoalForEditAsync_ReturnsNullWhenTrainingGoalBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new()
        {
            new TrainingGoal
            {
                Id = 1,
                Title = "Other User Goal",
                TargetDistance = 5000,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                UserId = SecondUserId,
            },
        };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        // Act
        EditTrainingGoalResponseModel? actualResult = await _trainingGoalService
            .GetTrainingGoalForEditAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-EDIT-03")]
    [Property("Requirement", "REQ-TGS-EDIT-05")]
    [Property("Requirement", "REQ-TGS-EDIT-07")]
    public async Task EditTrainingGoalAsync_ReturnsSuccessWhenRequestIsValid_Positive()
    {
        // Arrange
        TrainingGoal trainingGoalMock = new()
        {
            Id = 1,
            Title = "Old Goal Title",
            TargetDistance = 10000,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            UserId = FirstUserId,
            TrainingPlans = new List<TrainingPlan>
            {
                new TrainingPlan
                {
                    Id = 1,
                    Title = "Endurance Base Plan",
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today.AddDays(20),
                    UserId = FirstUserId,
                },
            },
        };

        List<TrainingGoal> trainingGoalsMock = new() { trainingGoalMock };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.All())
            .Returns(trainingGoalsMock.BuildMock());

        EditTrainingGoalRequestModel requestMock = new()
        {
            Id = 1,
            Title = "Updated Goal Title",
            TargetDistance = 15000,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(20),
        };

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _trainingGoalService
            .EditTrainingGoalAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());
        Assert.That(trainingGoalMock.Title, Is.EqualTo(requestMock.Title));

        _trainingGoalRepositoryMock.Verify(tg => tg.All(), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-EDIT-01")]
    [Property("Requirement", "REQ-TGS-EDIT-02")]
    public async Task EditTrainingGoalAsync_ReturnsInvalidRequestWhenRequestOrPeriodIsInvalid_Negative()
    {
        // Arrange
        EditTrainingGoalRequestModel requestMock = new()
        {
            Id = 1,
            Title = "Ab",
            TargetDistance = 10,
            StartDate = DateTime.Today.AddDays(10),
            EndDate = DateTime.Today,
        };

        // Act
        ServiceResult actualResult = await _trainingGoalService
            .EditTrainingGoalAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingGoalRepositoryMock.Verify(tg => tg.All(), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-EDIT-03")]
    [Property("Requirement", "REQ-TGS-EDIT-04")]
    public async Task EditTrainingGoalAsync_ReturnsNotFoundWhenTrainingGoalDoesNotExist_Negative()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new();

        _trainingGoalRepositoryMock
            .Setup(tg => tg.All())
            .Returns(trainingGoalsMock.BuildMock());

        EditTrainingGoalRequestModel requestMock = new()
        {
            Id = 99,
            Title = "Updated Goal Title",
            TargetDistance = 15000,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
        };

        // Act
        ServiceResult actualResult = await _trainingGoalService
            .EditTrainingGoalAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-EDIT-03")]
    [Property("Requirement", "REQ-TGS-EDIT-04")]
    public async Task EditTrainingGoalAsync_ReturnsNotFoundWhenTrainingGoalBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new()
        {
            new TrainingGoal
            {
                Id = 1,
                Title = "Other User Goal",
                TargetDistance = 5000,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                UserId = SecondUserId,
            },
        };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.All())
            .Returns(trainingGoalsMock.BuildMock());

        EditTrainingGoalRequestModel requestMock = new()
        {
            Id = 1,
            Title = "Updated Goal Title",
            TargetDistance = 15000,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
        };

        // Act
        ServiceResult actualResult = await _trainingGoalService
            .EditTrainingGoalAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-EDIT-05")]
    [Property("Requirement", "REQ-TGS-EDIT-06")]
    public async Task EditTrainingGoalAsync_ReturnsInvalidRequestWhenExistingTrainingPlanFallsOutsideNewPeriod_Negative()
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
                EndDate = DateTime.Today.AddDays(30),
                UserId = FirstUserId,
                TrainingPlans = new List<TrainingPlan>
                {
                    new TrainingPlan
                    {
                        Id = 1,
                        Title = "Endurance Base Plan",
                        StartDate = DateTime.Today,
                        EndDate = DateTime.Today.AddDays(25),
                        UserId = FirstUserId,
                    },
                },
            },
        };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.All())
            .Returns(trainingGoalsMock.BuildMock());

        EditTrainingGoalRequestModel requestMock = new()
        {
            Id = 1,
            Title = "10km Monthly Goal",
            TargetDistance = 10000,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(15),
        };

        // Act
        ServiceResult actualResult = await _trainingGoalService
            .EditTrainingGoalAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-REM-01")]
    [Property("Requirement", "REQ-TGS-REM-03")]
    [Property("Requirement", "REQ-TGS-REM-04")]
    [Property("Requirement", "REQ-TGS-REM-05")]
    public async Task RemoveTrainingGoalAsync_RemovesTrainingGoalAndDisassociatesPlans_Positive()
    {
        // Arrange
        TrainingGoal trainingGoalMock = new()
        {
            Id = 1,
            Title = "10km Monthly Goal",
            TargetDistance = 10000,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            UserId = FirstUserId,
        };

        TrainingPlan referencingPlanMock = new()
        {
            Id = 1,
            Title = "Endurance Base Plan",
            TrainingGoalId = 1,
            TrainingGoal = trainingGoalMock,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(14),
            UserId = FirstUserId,
        };

        List<TrainingGoal> trainingGoalsMock = new() { trainingGoalMock };
        List<TrainingPlan> trainingPlansMock = new() { referencingPlanMock };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.All())
            .Returns(trainingGoalsMock.BuildMock());

        _trainingPlanRepositoryMock
            .Setup(tp => tp.All())
            .Returns(trainingPlansMock.BuildMock());

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _trainingGoalService
            .RemoveTrainingGoalAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());
        Assert.That(referencingPlanMock.TrainingGoalId, Is.Null);
        Assert.That(referencingPlanMock.TrainingGoal, Is.Null);

        _trainingGoalRepositoryMock.Verify(tg => tg.All(), Times.Once);
        _trainingGoalRepositoryMock.Verify(tg => tg.Remove(trainingGoalMock), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-REM-02")]
    public async Task RemoveTrainingGoalAsync_ReturnsNotFoundWhenTrainingGoalDoesNotExist_Negative()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new();

        _trainingGoalRepositoryMock
            .Setup(tg => tg.All())
            .Returns(trainingGoalsMock.BuildMock());

        // Act
        ServiceResult actualResult = await _trainingGoalService
            .RemoveTrainingGoalAsync(99, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.All(), Times.Never);
        _trainingGoalRepositoryMock.Verify(tg => tg.Remove(It.IsAny<TrainingGoal>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-REM-01")]
    [Property("Requirement", "REQ-TGS-REM-02")]
    public async Task RemoveTrainingGoalAsync_ReturnsNotFoundWhenTrainingGoalBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new()
        {
            new TrainingGoal
            {
                Id = 1,
                Title = "Other User Goal",
                TargetDistance = 5000,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                UserId = SecondUserId,
            },
        };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.All())
            .Returns(trainingGoalsMock.BuildMock());

        // Act
        ServiceResult actualResult = await _trainingGoalService
            .RemoveTrainingGoalAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingGoalRepositoryMock.Verify(tg => tg.Remove(It.IsAny<TrainingGoal>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-DET-01")]
    [Property("Requirement", "REQ-TGS-DET-03")]
    public async Task GetTrainingGoalDetailsAsync_ReturnsMappedDetails_Positive()
    {
        // Arrange
        TrainingGoal trainingGoalMock = new()
        {
            Id = 1,
            Title = "10km Monthly Goal",
            TargetDistance = 10000,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            UserId = FirstUserId,
        };

        List<TrainingGoal> trainingGoalsMock = new() { trainingGoalMock };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        TrainingGoalDetailsResponseModel expectedResult = new()
        {
            Id = trainingGoalMock.Id,
            Title = trainingGoalMock.Title,
            TargetDistance = trainingGoalMock.TargetDistance,
            StartDate = trainingGoalMock.StartDate,
            EndDate = trainingGoalMock.EndDate,
        };

        // Act
        TrainingGoalDetailsResponseModel? actualResult = await _trainingGoalService
            .GetTrainingGoalDetailsAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _trainingGoalRepositoryMock.Verify(tg => tg.AllAsNoTracking(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-DET-02")]
    public async Task GetTrainingGoalDetailsAsync_ReturnsNullWhenTrainingGoalDoesNotExist_Negative()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new();

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        // Act
        TrainingGoalDetailsResponseModel? actualResult = await _trainingGoalService
            .GetTrainingGoalDetailsAsync(99, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-DET-01")]
    [Property("Requirement", "REQ-TGS-DET-02")]
    public async Task GetTrainingGoalDetailsAsync_ReturnsNullWhenTrainingGoalBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new()
        {
            new TrainingGoal
            {
                Id = 1,
                Title = "Other User Goal",
                TargetDistance = 5000,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                UserId = SecondUserId,
            },
        };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        // Act
        TrainingGoalDetailsResponseModel? actualResult = await _trainingGoalService
            .GetTrainingGoalDetailsAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-TGS-GETALL-01")]
    [Property("Requirement", "REQ-TGS-GETALL-02")]
    public async Task GetAllTrainingGoalsAsync_ReturnsMappedTrainingGoals_Positive()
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
                EndDate = DateTime.Today.AddDays(30),
                UserId = FirstUserId,
            },
            new TrainingGoal
            {
                Id = 2,
                Title = "Other User Goal",
                TargetDistance = 5000,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(14),
                UserId = SecondUserId,
            },
        };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        IEnumerable<AllTrainingGoalsResponseModel> expectedResult = trainingGoalsMock
            .Where(tg => tg.UserId == FirstUserId)
            .Select(tg => new AllTrainingGoalsResponseModel
            {
                Id = tg.Id,
                Title = tg.Title,
                TargetDistance = tg.TargetDistance,
                StartDate = tg.StartDate,
                EndDate = tg.EndDate,
            })
            .ToArray();

        // Act
        IEnumerable<AllTrainingGoalsResponseModel> actualResult = await _trainingGoalService
            .GetAllTrainingGoalsAsync(FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());
    }

    [Test]
    [Property("Requirement", "REQ-TGS-GETALL-04")]
    public async Task GetAllTrainingGoalsAsync_ReturnsTrainingGoalsOrderedByStartDateEndDateThenId_Positive()
    {
        // Arrange
        DateTime today = DateTime.Today;
        List<TrainingGoal> trainingGoalsMock = new()
        {
            new TrainingGoal { Id = 4, Title = "Later Start", TargetDistance = 5000, StartDate = today.AddDays(5), EndDate = today.AddDays(20), UserId = FirstUserId },
            new TrainingGoal { Id = 3, Title = "Same Dates Higher Id", TargetDistance = 5000, StartDate = today, EndDate = today.AddDays(10), UserId = FirstUserId },
            new TrainingGoal { Id = 1, Title = "Later End", TargetDistance = 5000, StartDate = today, EndDate = today.AddDays(15), UserId = FirstUserId },
            new TrainingGoal { Id = 2, Title = "Same Dates Lower Id", TargetDistance = 5000, StartDate = today, EndDate = today.AddDays(10), UserId = FirstUserId },
        };

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        // Act
        AllTrainingGoalsResponseModel[] actualResult = (await _trainingGoalService
            .GetAllTrainingGoalsAsync(FirstUserId))
            .ToArray();

        // Assert
        Assert.That(actualResult.Select(g => g.Id), Is.EqualTo(new[] { 2, 3, 1, 4 }));
    }

    [Test]
    [Property("Requirement", "REQ-TGS-GETALL-03")]
    public async Task GetAllTrainingGoalsAsync_ReturnsEmptyCollectionWhenNoTrainingGoalsExist_Positive()
    {
        // Arrange
        List<TrainingGoal> trainingGoalsMock = new();

        _trainingGoalRepositoryMock
            .Setup(tg => tg.AllAsNoTracking())
            .Returns(trainingGoalsMock.BuildMock());

        // Act
        IEnumerable<AllTrainingGoalsResponseModel> actualResult = await _trainingGoalService
            .GetAllTrainingGoalsAsync(FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Empty);
    }
}
