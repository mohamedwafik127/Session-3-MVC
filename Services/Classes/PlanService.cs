using AutoMapper;
using WebApplication1.Repos.PlanRepos;
using WebApplication1.Services.Interfaces;
using WebApplication1.ViewModels.Plans;

namespace WebApplication1.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IplanRepo planRepo;
        private readonly IMapper mapper;
        public PlanService(IplanRepo planRepo, IMapper mapper)
        {
            this.planRepo = planRepo;
            this.mapper = mapper;
        }

        public async Task<bool> ActivatePlanAsync(int id)
        {
            var plan = await planRepo.GetPlanByIdAsync(id);

            if (plan == null || plan.IsActive)
            {
                return false;
            }

            plan.IsActive = true;
            await planRepo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeactivatePlanAsync(int id)
        {
            var plan = await planRepo.GetPlanByIdAsync(id);

            if (plan == null || !plan.IsActive)
            {
                return false;
            }

            if (await planRepo.HasLiveMembershipsAsync(id))
            {
                return false;
            }

            plan.IsActive = false;
            await planRepo.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync()
        {
            var plans = await planRepo.GetAllPlansAsync();
            return mapper.Map<IEnumerable<PlanViewModel>>(plans);
        }

        public async Task<UpdatePlanViewModel?> GetPlanForEditAsync(int id)
        {
            var plan = await planRepo.GetPlanByIdAsync(id);

            if (plan == null || !plan.IsActive || await planRepo.HasLiveMembershipsAsync(id))
            {
                return null;
            }

            return mapper.Map<UpdatePlanViewModel>(plan);
        }

        public async Task<PlanViewModel> GetPlanViewAsync(int id)
        {
            var plan = await planRepo.GetPlanByIdAsync(id);
            if (plan == null || !plan.IsActive)
            {
                return null;
            }
            return mapper.Map<PlanViewModel>(plan);
        }
        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model)
        {
            var plan = await planRepo.GetPlanByIdAsync(id);

            if (plan == null || !plan.IsActive || await planRepo.HasLiveMembershipsAsync(id))
            {
                return false;
            }

            mapper.Map(model, plan);

            await planRepo.SaveChangesAsync();
            return true;
        }

    }
}
