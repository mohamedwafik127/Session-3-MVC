using WebApplication1.ViewModels.Plans;

namespace WebApplication1.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync();
        Task<PlanViewModel?> GetPlanViewAsync(int id);
        Task<UpdatePlanViewModel?> GetPlanForEditAsync(int id);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model);
        Task<bool> ActivatePlanAsync(int id);
        Task<bool> DeactivatePlanAsync(int id);
    }
}
