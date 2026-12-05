using AutoMapper;
using GymManagementSystem.BLL.Helpers;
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
            var sessions =  await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategoryAsync(ct: ct);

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

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate)
                return Result.Validation("End date must be after the start date.");

            if (model.StartDate < DateTime.Now)
                return Result.Validation("Start date cannot be in the past.");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId, ct);
            if (trainer == null)
                return Result.NotFound("Trainer not found.");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId, ct);
            if (category == null)
                return Result.NotFound("Category not found.");

            if (!CanTeach(trainer, category))
                return Result.Validation($"{trainer.Name} cannot teach {category.CategoryName}. The category must match the trainer's speciality.");

            var hasOverlap = await _unitOfWork.SessionRepository.AnyAsync(s => s.TrainerId == model.TrainerId
                                                                              && s.StartDate < model.EndDate
                                                                              && s.EndDate > model.StartDate, ct);
            if (hasOverlap)
                return Result.Fail("The trainer already has a session during this time.");

            var session = _mapper.Map<Session>(model);

            _unitOfWork.SessionRepository.Add(session);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("The session could not be saved.");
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

      
        
        public async Task<SessionViewModel?> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetSessionWithTrainerAndCategoryAsync(sessionId, ct);
            if (session == null)
                return null;
            var sessionViewModel = _mapper.Map<SessionViewModel>(session);
            sessionViewModel.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            return sessionViewModel;
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if (session == null || !await IsSessionValidForUpdate(session, ct))
                return null;
            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<Result> UpdateSessionAsync(int sessionId, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if (session == null)
                return Result.NotFound("Session not found.");

            if (session.StartDate <= DateTime.Now)
                return Result.Validation("Cannot update a session that has already started.");

            var bookingCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            if (bookingCount > 0)
                return Result.Validation("Cannot update a session that has bookings.");

            if (model.EndDate <= model.StartDate)
                return Result.Validation("End date must be after the start date.");

            if (model.StartDate < DateTime.Now)
                return Result.Validation("Start date cannot be in the past.");

            var trainerRepo = _unitOfWork.GetRepository<Trainer>();
            var trainer = await trainerRepo.GetByIdAsync(model.TrainerId, ct);
            if (trainer == null)
                return Result.NotFound("Trainer not found.");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(session.CategoryId, ct);
            if (category == null)
                return Result.NotFound("Category not found.");

            if (!CanTeach(trainer, category))
                return Result.Validation($"{trainer.Name} cannot teach {category.CategoryName}. The category must match the trainer's speciality.");

            var hasOverlap = await _unitOfWork.SessionRepository.AnyAsync(s => s.TrainerId == model.TrainerId
                                                                              && s.Id != session.Id
                                                                              && s.StartDate < model.EndDate
                                                                              && s.EndDate > model.StartDate, ct);
            if (hasOverlap)
                return Result.Fail("The trainer already has a session during this time.");

            _mapper.Map(model, session);
            session.UpdatedAt = DateTime.Now;

            _unitOfWork.SessionRepository.Update(session);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            
            return result > 0 ? Result.Ok() : Result.Fail("The session could not be updated.");
        }


        private async Task<bool> IsSessionValidForUpdate(Session session , CancellationToken ct = default) 
        {
            if (session.StartDate <= DateTime.Now)
                return false;
            var bookingCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            return bookingCount == 0;
        }

        private static bool CanTeach(Trainer trainer, Category category)
        {
            if (trainer.Specialities == Specialities.GeneralFitness)
                return true;
            return Enum.TryParse<Specialities>(category.CategoryName, true, out var categorySpeciality)
                   && categorySpeciality == trainer.Specialities;
        }
        public async Task<Result> RemoveSessionAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if (session == null)
                return Result.NotFound("Session not found.");

            if (session.StartDate <= DateTime.Now)
                return Result.Fail("Cannot remove an ongoing or completed session.");
            if (await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct) > 0)
                return Result.Fail("Cannot remove a session that has bookings.");
            _unitOfWork.SessionRepository.Delete(session);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("The session could not be removed.");
        }

    }
}
