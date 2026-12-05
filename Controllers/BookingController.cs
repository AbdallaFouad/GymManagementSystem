using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.BookingViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var bookings = await _bookingService.GetAllSessionsAsync(ct);
            return View(bookings);
        }

        public async Task<IActionResult> GetMembersForUpcomingSession(int id,CancellationToken ct = default)
        {
            var members = await _bookingService.GetMembersForUpcomingSessionAsync(id, ct);
            return View(members);
        }

        public async Task<IActionResult> GetMembersForOngoingSession(int id, CancellationToken ct = default)
        {
            var members = await _bookingService.GetMembersForOngoingSessionAsync(id, ct);
            return View(members);
        }

        public async Task<IActionResult> Create(int id,CancellationToken ct)
        {
            var members = await _bookingService.GetMembersForDropdownAsync(id, ct);

            ViewBag.Members = new SelectList(members, "Id", "Name");
            ViewBag.SessionId = id;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookingViewModel model, CancellationToken ct = default)
        {
            var result = await _bookingService.CreateBookingAsync(model,ct);
            TempData[result.Success? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Booking created successfully." : result.Error;



            return RedirectToAction(nameof(GetMembersForUpcomingSession), new { id = model.SessionId });
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId, int sessionId, CancellationToken ct = default)
        {
            var result = await _bookingService.CancelBookingAsync(sessionId, memberId, ct);
            TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Booking cancelled successfully." : result.Error;
            return RedirectToAction(nameof(GetMembersForUpcomingSession), new { id = sessionId });
        }

        [HttpPost]
        public async Task<IActionResult> Attended(int memberId, int sessionId, CancellationToken ct = default)
        {
            var result = await _bookingService.MarkAttendanceAsync(sessionId, memberId, ct);
            TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Attendance marked successfully." : result.Error;
            return RedirectToAction(nameof(GetMembersForOngoingSession), new { id = sessionId });
        }   

    }
}
