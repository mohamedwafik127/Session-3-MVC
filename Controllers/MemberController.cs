using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services.Interfaces;
using WebApplication1.ViewModels.Member;
namespace WebApplication1.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }

        public async Task<IActionResult> Index()
        {
            var members = await memberService.GetAllMembersAsync();
            return View(members);
        }

        public IActionResult Create()
        {
            return View(new MemberViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MemberViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var error = await memberService.CreateMemberAsync(model);
            if (error != null)
            {
                ModelState.AddModelError("", error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Member registered successfully.";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int id)
        {
            var member = await memberService.GetMemberByIdAsync(id);
            if (member == null)
                return NotFound();

            return View(member);
        }
    }
}