using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Repos;

namespace WebApplication1.Controllers
{
    public class PlanController : Controller
    {
        private IplanRepo planRepo;

        public PlanController(IplanRepo planRepo)
        {
            this.planRepo = planRepo;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetAllPlansAsync();
            return View(plans);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var plan = await planRepo.GetPlanByIdAsync(id);
            if (plan == null)
            {
                return NotFound();
            }

            if (!plan.IsActive || await planRepo.HasLiveMembershipsAsync(id))
            {
                TempData["Error"] = $"\"{plan.Name}\" can't be edited right now: it's inactive or has active/upcoming memberships.";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, Plan model)
        {
            if (id != model.ID)
                return BadRequest();

            var plan = await planRepo.GetPlanByIdAsync(id);
            if (plan is null)
                return NotFound();

            if (!plan.IsActive || await planRepo.HasLiveMembershipsAsync(id))
            {
                TempData["Error"] = $"\"{plan.Name}\" can't be edited right now: it's inactive or has active/upcoming memberships.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
                return View(model);

            plan.Name = model.Name;
            plan.Price = model.Price;
            plan.DurationInDays = model.DurationInDays;
            plan.Description = model.Description;

            await planRepo.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
