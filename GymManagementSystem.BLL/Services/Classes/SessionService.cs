using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SessionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions =  await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategoryAsync(ct);

            if (!sessions.Any())
            {
                return [];
            }

                var sessionViewModels = sessions.OrderByDescending(s => s.StartDate).Select(s => new SessionViewModel
            {
                Id = s.Id,
                Description = s.Description,
                CategoryName = s.Category.CategoryName,
                TrainerName = s.Trainer.Name,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
            });
            foreach (var session in sessionViewModels)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            }
            return sessionViewModels;
        }
    }
}
