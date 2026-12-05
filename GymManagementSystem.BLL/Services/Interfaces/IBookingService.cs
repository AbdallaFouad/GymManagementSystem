using GymManagementSystem.BLL.Helpers;
using GymManagementSystem.BLL.ViewModels.BookingViewModels;
using GymManagementSystem.BLL.ViewModels.MembershipViewModels;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface IBookingService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberForSessionViewModel>> GetMembersForUpcomingSessionAsync(int sessionId, CancellationToken ct = default);
        Task<IEnumerable<MemberForSessionViewModel>> GetMembersForOngoingSessionAsync(int sessionId, CancellationToken ct = default);
        Task<IEnumerable<MemberSelectDropdownViewModel>> GetMembersForDropdownAsync(int sessionId, CancellationToken ct = default);

        Task<Result> CreateBookingAsync(CreateBookingViewModel viewModel, CancellationToken ct = default);
        Task<Result> CancelBookingAsync(int sessionId, int memberId, CancellationToken ct = default);
        Task<Result> MarkAttendanceAsync(int sessionId, int memberId, CancellationToken ct = default);
    }
}
