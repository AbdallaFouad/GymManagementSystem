using AutoMapper;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Data.Models.Enums;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

       

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions =  await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategoryAsync(ct);

            if (!sessions.Any())
            {
                return [];
            }

            var sessionViewModels = _mapper.Map<IEnumerable<SessionViewModel>>(sessions.OrderByDescending(s => s.StartDate)).ToList();
            foreach (var session in sessionViewModels)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            }
            return sessionViewModels;
        }

        public async Task<(bool Success, string Message)> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate)
                return (false, "End date must be after the start date.");

            if (model.StartDate < DateTime.Now)
                return (false, "Start date cannot be in the past.");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId, ct);
            if (trainer == null)
                return (false, "The selected trainer does not exist.");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId, ct);
            if (category == null)
                return (false, "The selected category does not exist.");

            // A General Fitness trainer can teach any category, other trainers only their own speciality.
            var isGeneralFitness = trainer.Specialities == Specialities.GeneralFitness;
            var categoryMatchesSpeciality = Enum.TryParse<Specialities>(category.CategoryName, true, out var categorySpeciality)
                                            && categorySpeciality == trainer.Specialities;
            if (!isGeneralFitness && !categoryMatchesSpeciality)
                return (false, $"{trainer.Name} cannot teach {category.CategoryName}. The category must match the trainer's speciality.");

            var hasOverlap = await _unitOfWork.SessionRepository.AnyAsync(s => s.TrainerId == model.TrainerId
                                                                              && s.StartDate < model.EndDate
                                                                              && s.EndDate > model.StartDate, ct);
            if (hasOverlap)
                return (false, "The trainer already has a session during this time.");

            var session = _mapper.Map<Session>(model);

            _unitOfWork.SessionRepository.AddAsync(session);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? (true, "Session created successfully.") : (false, "The session could not be saved.");
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoriesForDropDownAsync(CancellationToken ct = default)
        {
            var categroies = await _unitOfWork.GetRepository<Category>().GetAllAsync(ct : ct);
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(categroies);
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }
    }
}
