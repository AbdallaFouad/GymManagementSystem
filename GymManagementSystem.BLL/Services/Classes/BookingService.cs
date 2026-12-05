using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.BLL.Helpers;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.BookingViewModels;
using GymManagementSystem.BLL.ViewModels.MembershipViewModels;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class BookingService : IBookingService
    {
     
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookingService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategoryAsync(x => x.EndDate >= DateTime.Now, ct);
            var mappedSessions = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            foreach(var session in mappedSessions)
            {
                session.AvailableSlots = session.Capacity - await  _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            }
            return mappedSessions;
        }


        public async Task<Result> CreateBookingAsync(CreateBookingViewModel model, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(model.SessionId, ct);
            if (session is null)
                return Result.NotFound("Session not found.");
            if (session.StartDate <= DateTime.Now)
                return Result.Fail("Cannot book a session that has already started.");

            var hasActiveMembership = await _unitOfWork.MembershipRepository.AnyAsync(m => m.MemberId == model.MemberId && m.EndDate > DateTime.Now, ct);
            if (!hasActiveMembership)
                return Result.Fail("Member does not have an active membership.");

            var existingBooking = await _unitOfWork.BookingRepository.AnyAsync(B => B.SessionId == model.SessionId && B.MemberId == model.MemberId, ct);
            if (existingBooking)
                return Result.Fail("Booking already exists for this member and session.");
            var booked = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(model.SessionId, ct);
            if (booked >= session.Capacity)
                return Result.Fail("Session is fully booked.");


            var booking = _mapper.Map<Booking>(model);
            _unitOfWork.BookingRepository.Add(booking);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to create booking.");

        }


        public async Task<IEnumerable<MemberForSessionViewModel>> GetMembersForUpcomingSessionAsync(int sessionId, CancellationToken ct = default)
        {
            var bookings = await _unitOfWork.BookingRepository.GetBookingsWithMembersBySessionIdAsync(sessionId, ct);
            return _mapper.Map<IEnumerable<MemberForSessionViewModel>>(bookings);
        }

        public async Task<IEnumerable<MemberForSessionViewModel>> GetMembersForOngoingSessionAsync(int sessionId, CancellationToken ct = default)
        {
            var bookings = await _unitOfWork.BookingRepository.GetBookingsWithMembersBySessionIdAsync(sessionId, ct);
            return bookings.Select(b => new MemberForSessionViewModel
            {
                SessionId = b.SessionId,
                MemberId = b.MemberId,
                MemberName = b.Member.Name,
                BookingDate = b.CreatedAt.ToString("yyyy-MM-dd"),
                IsAttended = b.IsAttended
            });
        }

       

        public async Task<IEnumerable<MemberSelectDropdownViewModel>> GetMembersForDropdownAsync(int sessionId, CancellationToken ct = default)
        {

            var booking = await _unitOfWork.BookingRepository.GetAllAsync(x => x.SessionId == sessionId, ct: ct);
            var availaleMembersIds = booking.Select(b => b.MemberId);
            var availableMembers = await _unitOfWork.GetRepository<DAL.Data.Models.Member>().GetAllAsync(m => !availaleMembersIds.Contains(m.Id), ct: ct);
            return _mapper.Map<IEnumerable<MemberSelectDropdownViewModel>>(availableMembers);
        }

        public async Task<Result> MarkAttendanceAsync(int sessionId, int memberId, CancellationToken ct = default)
        {
           
            var booking = await _unitOfWork.BookingRepository.FirstOrDefault(b => b.SessionId == sessionId && b.MemberId == memberId, true, ct);
            if (booking is null)
                return Result.NotFound("Booking not found.");
            booking.IsAttended = true;
            booking.UpdatedAt = DateTime.Now;
            _unitOfWork.BookingRepository.Update(booking);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to mark attendance.");

        }
        public async Task<Result> CancelBookingAsync(int sessionId, int memberId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if (session is null)
                return Result.NotFound("Session not found.");
            if (session.StartDate <= DateTime.Now)
                return Result.Fail("Cannot cancel a booking for a session that has already started.");

            var booking = await _unitOfWork.BookingRepository.FirstOrDefault(b => b.SessionId == sessionId && b.MemberId == memberId, true, ct);
            if (booking is null)
                return Result.NotFound("Booking not found.");

            _unitOfWork.BookingRepository.Delete(booking);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to cancel booking.");
        }

       
    }
}
