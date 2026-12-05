using SwimTrack.Shared.Enums;

namespace SwimTrack.Web.ViewModels.TrainingPlan.ViewModels;

public class AllTrainingPlansPageViewModel
{
    private readonly IReadOnlyCollection<AllTrainingPlansViewModel> _allTrainingPlans;

    public AllTrainingPlansPageViewModel(
        IReadOnlyCollection<AllTrainingPlansViewModel> allTrainingPlans,
        IReadOnlyCollection<AllTrainingPlansViewModel> filteredTrainingPlans,
        TrainingPlanStatus? selectedStatus)
    {
        _allTrainingPlans = allTrainingPlans;
        TrainingPlans = filteredTrainingPlans;
        SelectedStatus = selectedStatus;
        Dashboard = new(_allTrainingPlans);
    }

    public IReadOnlyCollection<AllTrainingPlansViewModel> TrainingPlans { get; }

    public TrainingPlanDashboardViewModel Dashboard { get; }

    public TrainingPlanStatus? SelectedStatus { get; }

    public int TotalPlansCount
        => _allTrainingPlans.Count;

    public bool HasUserPlans
        => TotalPlansCount > 0;

    public bool HasFilteredPlans
        => TrainingPlans.Count > 0;

    public bool HasMorePlans
        => TrainingPlans.Count < (SelectedStatus.HasValue
            ? GetStatusCount(SelectedStatus.Value)
            : TotalPlansCount);

    public int GetStatusCount(TrainingPlanStatus status)
        => _allTrainingPlans.Count(tp => tp.Status == status);
}
