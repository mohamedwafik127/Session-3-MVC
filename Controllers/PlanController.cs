using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services.Interfaces;
using WebApplication1.ViewModels.Plans;

namespace WebApplication1.Controllers
{
    public class PlanController : Controller
    {
        private IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }
        public async Task<IActionResult> Index()
        {

            var planViewModels = await planService.GetAllPlansAsync();

            return View(planViewModels);
        }

        public async Task<IActionResult> Edit(int id)
        {

            var planViewModel = await planService.GetPlanForEditAsync(id);

            if (planViewModel == null)
            {
                TempData["Error"] = "This plan can't be edited: it doesn't exist, is inactive, or has active/upcoming memberships.";
                return RedirectToAction(nameof(Index));
            }

            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel model)
        {
            if (id != model.ID)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var updated = await planService.UpdatePlanAsync(id, model);
            if (!updated)
            {
                TempData["Error"] = "This plan can't be edited: it doesn't exist, is inactive, or has active/upcoming memberships.";
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var activated = await planService.ActivatePlanAsync(id);
            if (activated)
                TempData["SuccessMessage"] = "Plan activated.";
            else
                TempData["ErrorMessage"] = "Plan can't be activated: it doesn't exist or is already active.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var deactivated = await planService.DeactivatePlanAsync(id);
            if (deactivated)
                TempData["SuccessMessage"] = "Plan deactivated.";
            else
                TempData["ErrorMessage"] = "Plan can't be deactivated: it doesn't exist, is already inactive, or has active/upcoming memberships.";

            return RedirectToAction(nameof(Index));
        }
    }
}
