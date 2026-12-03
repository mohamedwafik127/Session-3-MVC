using WebApplication1.Models;

namespace WebApplication1.Repos.PlanRepos
{
    public interface IplanRepo
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync();
        Task<Plan?> GetPlanByIdAsync(int id);
        Task<bool> HasLiveMembershipsAsync(int planId);
        Task SaveChangesAsync();
    }
}