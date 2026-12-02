using SwimTrack.Services.DTOs.SwimmingPool.Response;
using SwimTrack.Services.DTOs.TrainingGoal.Response;
using SwimTrack.Services.DTOs.Workout.Response;
using SwimTrack.Shared.Enums;

namespace SwimTrack.Services.DTOs.TrainingPlan.Response;

public class AllTrainingPlansResponseModel
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public TrainingGoalResponseModel? TrainingGoal { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public TrainingPlanStatus Status { get; set; }

    public IReadOnlyCollection<WorkoutResponseModel> Workouts { get; set; } = new List<WorkoutResponseModel>();

    public SwimmingPoolResponseModel? SwimmingPool { get; set; }
}
