using SwimTrack.Shared.Enums;

namespace SwimTrack.Services.DTOs.TrainingPlan.Request;

public class GetAllTrainingPlansRequestModel
{
    public TrainingPlanStatus? Status { get; set; }
}
