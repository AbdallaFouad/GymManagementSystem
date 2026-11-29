using GymManagementSystem.BLL.Services.Classes;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize]
    public class SessionsController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionsController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {   var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        public async Task <IActionResult> Create(CancellationToken ct)
        {
            await populateDropDownAsync(ct);
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await populateDropDownAsync(ct);
                return View(model);
            }
            var result = await _sessionService.CreateSessionAsync(model, ct);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Session created successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.Error;
            await populateDropDownAsync(ct);
            return View(model);
        }


        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionByIdAsync(id, ct);
            if (session == null)
            {
                 
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }



        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session == null) 
            {
                TempData["ErrorMessage"] = "Session cannot be edited (not found, already started or has bookings)";
                return RedirectToAction(nameof(Index));
            }
            await populateDropDownAsync(ct);
            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id , UpdateSessionViewModel model , CancellationToken ct) 
        {
            if (!ModelState.IsValid)
            {
                await populateDropDownAsync(ct);
                return View(model);
            }

            var result = await _sessionService.UpdateSessionAsync(id, model, ct);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Session updated successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.Error;
            await populateDropDownAsync(ct);
            return View(model);
        }

        public async Task<IActionResult> Delete(int id , CancellationToken ct) 
        {
            var session = await _sessionService.GetSessionByIdAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _sessionService.RemoveSessionAsync(id, ct);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Session deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = result.Error;
            }
            return RedirectToAction(nameof(Index));
        }


        private async Task populateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Categories = new SelectList (await _sessionService.GetCategoriesForDropDownAsync(ct), "Id", "CategoryName");
            ViewBag.Trainers = new SelectList (await _sessionService.GetTrainersForDropDownAsync(ct), "Id","TrainerName");
        }

    }
}
