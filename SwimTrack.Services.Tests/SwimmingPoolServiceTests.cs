using MockQueryable;
using Moq;

using SwimTrack.Data.Contracts;
using SwimTrack.Data.Models;
using SwimTrack.Data.Repository.Contracts;
using SwimTrack.Services.Common.Results;
using SwimTrack.Services.Contracts;
using SwimTrack.Services.DTOs.SwimmingPool.Request;
using SwimTrack.Services.DTOs.SwimmingPool.Response;

namespace SwimTrack.Services.Tests;

[TestFixture]
public class SwimmingPoolServiceTests
{
    private const string FirstUserId = "a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d";
    private const string SecondUserId = "b2c3d4e5-f6a7-4b8c-9d0e-1f2a3b4c5d6e";

    private Mock<ISwimmingPoolRepository> _swimmingPoolRepositoryMock = null!;
    private Mock<ITrainingPlanRepository> _trainingPlanRepositoryMock = null!;
    private Mock<IWorkoutResultRepository> _workoutResultRepositoryMock = null!;
    private Mock<IUnitOfWork> _unitOfWorkMock = null!;

    private ISwimmingPoolService _swimmingPoolService = null!;

    [SetUp]
    public void SetUp()
    {
        _swimmingPoolRepositoryMock = new();
        _trainingPlanRepositoryMock = new();
        _workoutResultRepositoryMock = new();
        _unitOfWorkMock = new();

        _swimmingPoolService = new SwimmingPoolService(
            _swimmingPoolRepositoryMock.Object,
            _trainingPlanRepositoryMock.Object,
            _workoutResultRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-CREATE-03")]
    [Property("Requirement", "REQ-SPS-CREATE-04")]
    public async Task CreateSwimmingPoolAsync_ReturnsSuccessWhenRequestIsValid_Positive()
    {
        // Arrange
        CreateSwimmingPoolRequestModel requestMock = new()
        {
            Name = "Spartak Olympic Pool",
            Length = 50,
            Location = "Sofia",
        };

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _swimmingPoolService
            .CreateSwimmingPoolAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _swimmingPoolRepositoryMock.Verify(sp => sp.AddAsync(It.IsAny<SwimmingPool>()), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-CREATE-01")]
    [Property("Requirement", "REQ-SPS-CREATE-02")]
    public async Task CreateSwimmingPoolAsync_ReturnsInvalidRequestWhenRequestIsInvalid_Negative()
    {
        // Arrange
        CreateSwimmingPoolRequestModel requestMock = new()
        {
            Name = "Ab",
            Length = 5,
            Location = "Sofia",
        };

        // Act
        ServiceResult actualResult = await _swimmingPoolService
            .CreateSwimmingPoolAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _swimmingPoolRepositoryMock.Verify(sp => sp.AddAsync(It.IsAny<SwimmingPool>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-GETEDIT-01")]
    [Property("Requirement", "REQ-SPS-GETEDIT-03")]
    public async Task GetSwimmingPoolForEditAsync_ReturnsMappedSwimmingPool_Positive()
    {
        // Arrange
        SwimmingPool swimmingPoolMock = new()
        {
            Id = 1,
            Name = "Spartak Olympic Pool",
            Length = 50,
            Location = "Sofia",
            UserId = FirstUserId,
        };

        List<SwimmingPool> swimmingPoolsMock = new() { swimmingPoolMock };

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        EditSwimmingPoolResponseModel expectedResult = new()
        {
            Id = swimmingPoolMock.Id,
            Name = swimmingPoolMock.Name,
            Length = swimmingPoolMock.Length,
            Location = swimmingPoolMock.Location,
        };

        // Act
        EditSwimmingPoolResponseModel? actualResult = await _swimmingPoolService
            .GetSwimmingPoolForEditAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _swimmingPoolRepositoryMock.Verify(sp => sp.AllAsNoTracking(), Times.Once);
        _swimmingPoolRepositoryMock.Verify(sp => sp.All(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-GETEDIT-02")]
    public async Task GetSwimmingPoolForEditAsync_ReturnsNullWhenSwimmingPoolDoesNotExist_Negative()
    {
        // Arrange
        List<SwimmingPool> swimmingPoolsMock = new();

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        // Act
        EditSwimmingPoolResponseModel? actualResult = await _swimmingPoolService
            .GetSwimmingPoolForEditAsync(99, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-GETEDIT-01")]
    [Property("Requirement", "REQ-SPS-GETEDIT-02")]
    public async Task GetSwimmingPoolForEditAsync_ReturnsNullWhenSwimmingPoolBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<SwimmingPool> swimmingPoolsMock = new()
        {
            new SwimmingPool
            {
                Id = 1,
                Name = "Diana Pool",
                Length = 25,
                Location = "Sofia",
                UserId = SecondUserId,
            },
        };

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        // Act
        EditSwimmingPoolResponseModel? actualResult = await _swimmingPoolService
            .GetSwimmingPoolForEditAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-EDIT-03")]
    [Property("Requirement", "REQ-SPS-EDIT-05")]
    public async Task EditSwimmingPoolAsync_ReturnsSuccessWhenRequestIsValid_Positive()
    {
        // Arrange
        SwimmingPool swimmingPoolMock = new()
        {
            Id = 1,
            Name = "Old Pool Name",
            Length = 25,
            Location = "Sofia",
            UserId = FirstUserId,
        };

        List<SwimmingPool> swimmingPoolsMock = new() { swimmingPoolMock };

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.All())
            .Returns(swimmingPoolsMock.BuildMock());

        EditSwimmingPoolRequestModel requestMock = new()
        {
            Id = 1,
            Name = "Spartak Olympic Pool",
            Length = 50,
            Location = "Sofia Center",
        };

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _swimmingPoolService
            .EditSwimmingPoolAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());
        Assert.That(swimmingPoolMock.Name, Is.EqualTo(requestMock.Name));
        Assert.That(swimmingPoolMock.Length, Is.EqualTo(requestMock.Length));

        _swimmingPoolRepositoryMock.Verify(sp => sp.All(), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-EDIT-01")]
    [Property("Requirement", "REQ-SPS-EDIT-02")]
    public async Task EditSwimmingPoolAsync_ReturnsInvalidRequestWhenRequestIsInvalid_Negative()
    {
        // Arrange
        EditSwimmingPoolRequestModel requestMock = new()
        {
            Id = 99,
            Name = "Ab",
            Length = 5,
            Location = "Sofia",
        };

        // Act
        ServiceResult actualResult = await _swimmingPoolService
            .EditSwimmingPoolAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.InvalidRequest));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _swimmingPoolRepositoryMock.Verify(sp => sp.All(), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-EDIT-03")]
    [Property("Requirement", "REQ-SPS-EDIT-04")]
    public async Task EditSwimmingPoolAsync_ReturnsNotFoundWhenSwimmingPoolDoesNotExist_Negative()
    {
        // Arrange
        List<SwimmingPool> swimmingPoolsMock = new();

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.All())
            .Returns(swimmingPoolsMock.BuildMock());

        EditSwimmingPoolRequestModel requestMock = new()
        {
            Id = 99,
            Name = "Spartak Olympic Pool",
            Length = 50,
            Location = "Sofia",
        };

        // Act
        ServiceResult actualResult = await _swimmingPoolService
            .EditSwimmingPoolAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-EDIT-03")]
    [Property("Requirement", "REQ-SPS-EDIT-04")]
    public async Task EditSwimmingPoolAsync_ReturnsNotFoundWhenSwimmingPoolBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<SwimmingPool> swimmingPoolsMock = new()
        {
            new SwimmingPool
            {
                Id = 1,
                Name = "Diana Pool",
                Length = 25,
                Location = "Sofia",
                UserId = SecondUserId,
            },
        };

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.All())
            .Returns(swimmingPoolsMock.BuildMock());

        EditSwimmingPoolRequestModel requestMock = new()
        {
            Id = 1,
            Name = "Spartak Olympic Pool",
            Length = 50,
            Location = "Sofia",
        };

        // Act
        ServiceResult actualResult = await _swimmingPoolService
            .EditSwimmingPoolAsync(requestMock, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-REM-01")]
    [Property("Requirement", "REQ-SPS-REM-03")]
    [Property("Requirement", "REQ-SPS-REM-04")]
    [Property("Requirement", "REQ-SPS-REM-05")]
    [Property("Requirement", "REQ-SPS-REM-06")]
    [Property("Requirement", "REQ-SPS-REM-07")]
    public async Task RemoveSwimmingPoolAsync_RemovesSwimmingPoolAndDisassociatesReferences_Positive()
    {
        // Arrange
        SwimmingPool swimmingPoolMock = new()
        {
            Id = 1,
            Name = "Spartak Olympic Pool",
            Length = 50,
            Location = "Sofia",
            UserId = FirstUserId,
        };

        TrainingPlan referencingPlanMock = new()
        {
            Id = 1,
            Title = "Endurance Base Plan",
            SwimmingPoolId = 1,
            SwimmingPool = swimmingPoolMock,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(14),
            UserId = FirstUserId,
        };

        WorkoutResult referencingWorkoutResultMock = new()
        {
            Id = 1,
            ActualDistance = 2000,
            ActualDuration = 45,
            CompletedOn = DateTime.Today,
            SwimmingPoolId = 1,
            SwimmingPool = swimmingPoolMock,
            WorkoutId = 1,
            Workout = new Workout
            {
                Id = 1,
                TrainingPlanId = 1,
                TrainingPlan = referencingPlanMock,
            },
        };

        List<SwimmingPool> swimmingPoolsMock = new() { swimmingPoolMock };
        List<TrainingPlan> trainingPlansMock = new() { referencingPlanMock };
        List<WorkoutResult> workoutResultsMock = new() { referencingWorkoutResultMock };

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.All())
            .Returns(swimmingPoolsMock.BuildMock());

        _trainingPlanRepositoryMock
            .Setup(tp => tp.All())
            .Returns(trainingPlansMock.BuildMock());

        _workoutResultRepositoryMock
            .Setup(wr => wr.All())
            .Returns(workoutResultsMock.BuildMock());

        ServiceResult expectedResult = ServiceResult.Success();

        // Act
        ServiceResult actualResult = await _swimmingPoolService
            .RemoveSwimmingPoolAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());
        Assert.That(referencingPlanMock.SwimmingPoolId, Is.Null);
        Assert.That(referencingPlanMock.SwimmingPool, Is.Null);
        Assert.That(referencingWorkoutResultMock.SwimmingPoolId, Is.Null);
        Assert.That(referencingWorkoutResultMock.SwimmingPool, Is.Null);

        _swimmingPoolRepositoryMock.Verify(sp => sp.All(), Times.Once);
        _swimmingPoolRepositoryMock.Verify(sp => sp.Remove(swimmingPoolMock), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-REM-02")]
    public async Task RemoveSwimmingPoolAsync_ReturnsNotFoundWhenSwimmingPoolDoesNotExist_Negative()
    {
        // Arrange
        List<SwimmingPool> swimmingPoolsMock = new();

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.All())
            .Returns(swimmingPoolsMock.BuildMock());

        // Act
        ServiceResult actualResult = await _swimmingPoolService
            .RemoveSwimmingPoolAsync(99, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _trainingPlanRepositoryMock.Verify(tp => tp.All(), Times.Never);
        _workoutResultRepositoryMock.Verify(wr => wr.All(), Times.Never);
        _swimmingPoolRepositoryMock.Verify(sp => sp.Remove(It.IsAny<SwimmingPool>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-REM-01")]
    [Property("Requirement", "REQ-SPS-REM-02")]
    public async Task RemoveSwimmingPoolAsync_ReturnsNotFoundWhenSwimmingPoolBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<SwimmingPool> swimmingPoolsMock = new()
        {
            new SwimmingPool
            {
                Id = 1,
                Name = "Diana Pool",
                Length = 25,
                Location = "Sofia",
                UserId = SecondUserId,
            },
        };

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.All())
            .Returns(swimmingPoolsMock.BuildMock());

        // Act
        ServiceResult actualResult = await _swimmingPoolService
            .RemoveSwimmingPoolAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult.Status, Is.EqualTo(ServiceResultStatus.NotFound));
        Assert.That(actualResult.Errors, Is.Not.Empty);

        _swimmingPoolRepositoryMock.Verify(sp => sp.Remove(It.IsAny<SwimmingPool>()), Times.Never);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(), Times.Never);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-DET-01")]
    [Property("Requirement", "REQ-SPS-DET-03")]
    public async Task GetSwimmingPoolDetailsAsync_ReturnsMappedDetails_Positive()
    {
        // Arrange
        SwimmingPool swimmingPoolMock = new()
        {
            Id = 1,
            Name = "Spartak Olympic Pool",
            Length = 50,
            Location = "Sofia",
            UserId = FirstUserId,
        };

        List<SwimmingPool> swimmingPoolsMock = new() { swimmingPoolMock };

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        SwimmingPoolDetailsResponseModel expectedResult = new()
        {
            Id = swimmingPoolMock.Id,
            Name = swimmingPoolMock.Name,
            Length = swimmingPoolMock.Length,
            Location = swimmingPoolMock.Location,
        };

        // Act
        SwimmingPoolDetailsResponseModel? actualResult = await _swimmingPoolService
            .GetSwimmingPoolDetailsAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());

        _swimmingPoolRepositoryMock.Verify(sp => sp.AllAsNoTracking(), Times.Once);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-DET-02")]
    public async Task GetSwimmingPoolDetailsAsync_ReturnsNullWhenSwimmingPoolDoesNotExist_Negative()
    {
        // Arrange
        List<SwimmingPool> swimmingPoolsMock = new();

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        // Act
        SwimmingPoolDetailsResponseModel? actualResult = await _swimmingPoolService
            .GetSwimmingPoolDetailsAsync(99, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-DET-01")]
    [Property("Requirement", "REQ-SPS-DET-02")]
    public async Task GetSwimmingPoolDetailsAsync_ReturnsNullWhenSwimmingPoolBelongsToAnotherUser_Negative()
    {
        // Arrange
        List<SwimmingPool> swimmingPoolsMock = new()
        {
            new SwimmingPool
            {
                Id = 1,
                Name = "Diana Pool",
                Length = 25,
                Location = "Sofia",
                UserId = SecondUserId,
            },
        };

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        // Act
        SwimmingPoolDetailsResponseModel? actualResult = await _swimmingPoolService
            .GetSwimmingPoolDetailsAsync(1, FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Null);
    }

    [Test]
    [Property("Requirement", "REQ-SPS-GETALL-01")]
    [Property("Requirement", "REQ-SPS-GETALL-02")]
    public async Task GetAllSwimmingPoolsAsync_ReturnsMappedSwimmingPools_Positive()
    {
        // Arrange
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
            new SwimmingPool
            {
                Id = 2,
                Name = "Diana Pool",
                Length = 25,
                Location = "Sofia",
                UserId = SecondUserId,
            },
        };

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        IEnumerable<AllSwimmingPoolsResponseModel> expectedResult = swimmingPoolsMock
            .Where(sp => sp.UserId == FirstUserId)
            .Select(sp => new AllSwimmingPoolsResponseModel
            {
                Id = sp.Id,
                Name = sp.Name,
                Length = sp.Length,
                Location = sp.Location,
            })
            .ToArray();

        // Act
        IEnumerable<AllSwimmingPoolsResponseModel> actualResult = await _swimmingPoolService
            .GetAllSwimmingPoolsAsync(FirstUserId);

        // Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult).UsingPropertiesComparer());
    }

    [Test]
    [Property("Requirement", "REQ-SPS-GETALL-04")]
    public async Task GetAllSwimmingPoolsAsync_ReturnsSwimmingPoolsOrderedByNameThenId_Positive()
    {
        // Arrange
        List<SwimmingPool> swimmingPoolsMock = new()
        {
            new SwimmingPool { Id = 3, Name = "Spartak", Length = 50, Location = "Sofia", UserId = FirstUserId },
            new SwimmingPool { Id = 1, Name = "Diana", Length = 25, Location = "Sofia", UserId = FirstUserId },
            new SwimmingPool { Id = 2, Name = "Spartak", Length = 25, Location = "Varna", UserId = FirstUserId },
        };

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        // Act
        AllSwimmingPoolsResponseModel[] actualResult = (await _swimmingPoolService
            .GetAllSwimmingPoolsAsync(FirstUserId))
            .ToArray();

        // Assert
        Assert.That(actualResult.Select(p => p.Id), Is.EqualTo(new[] { 1, 2, 3 }));
    }

    [Test]
    [Property("Requirement", "REQ-SPS-GETALL-03")]
    public async Task GetAllSwimmingPoolsAsync_ReturnsEmptyCollectionWhenNoSwimmingPoolsExist_Positive()
    {
        // Arrange
        List<SwimmingPool> swimmingPoolsMock = new();

        _swimmingPoolRepositoryMock
            .Setup(sp => sp.AllAsNoTracking())
            .Returns(swimmingPoolsMock.BuildMock());

        // Act
        IEnumerable<AllSwimmingPoolsResponseModel> actualResult = await _swimmingPoolService
            .GetAllSwimmingPoolsAsync(FirstUserId);

        // Assert
        Assert.That(actualResult, Is.Empty);
    }
}
