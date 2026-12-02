using SwimTrack.Shared.Enums;
using SwimTrack.Web.ViewModels.SwimmingPool.ViewModels;
using SwimTrack.Web.ViewModels.TrainingGoal.ViewModels;
using SwimTrack.Web.ViewModels.Workout.ViewModels;

namespace SwimTrack.Web.ViewModels.TrainingPlan.ViewModels;

public class AllTrainingPlansViewModel
{
    /* Model specific properties */
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public TrainingGoalViewModel? TrainingGoal { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public IReadOnlyCollection<WorkoutViewModel> Workouts { get; set; } = new List<WorkoutViewModel>();

    public TrainingPlanStatus Status { get; set; }

    public SwimmingPoolViewModel? SwimmingPool { get; set; }

    /* View specific properties */
    public int CompletedWorkouts
        => Workouts.Count(w => w.Status == WorkoutStatus.Completed);

    public int SkippedWorkouts
        => Workouts.Count(w => w.Status == WorkoutStatus.Skipped);

    public int PlannedWorkouts
        => Workouts.Count(w => w.Status == WorkoutStatus.Planned);

    public string StatusText
        => Status.ToString();
}
