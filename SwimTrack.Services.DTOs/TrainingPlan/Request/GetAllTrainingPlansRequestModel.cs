using SwimTrack.Shared.Enums;

namespace SwimTrack.Services.DTOs.TrainingPlan.Request;

public class GetAllTrainingPlansRequestModel
{
    public TrainingPlanStatus? Status { get; set; }

    public int? PageNumber { get; set; }

    public int? PageSize { get; set; }
}
