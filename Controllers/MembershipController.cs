using GymManagementSystem.BLL.Services.Classes;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }

        public async Task<IActionResult> Create (CancellationToken ct)
        {
            await PopulateDropdownAsync(ct);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel model ,CancellationToken ct) 
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownAsync(ct);
                return View(model);
            }
            var result = await _membershipService.CreateMembershipAsync(model,ct);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Membership created successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.Error;
            await PopulateDropdownAsync(ct);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id,CancellationToken ct)
        {
            var result = await _membershipService.DeleteActiveMembershipAsync(id, ct);

            TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Membership cancelled successfully" : result.Error;
            return RedirectToAction(nameof(Index));
        }


        private async Task PopulateDropdownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropdownAsync(ct),"Id","Name");
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropdownAsync(ct), "Id", "Name");

        }
    }
}
