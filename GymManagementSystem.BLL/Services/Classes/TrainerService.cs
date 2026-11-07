using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.TrainerViewModel;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IGenericRepository<Trainer> _trainerRepo;
        private readonly IGenericRepository<Session> _sessionRepo;

        public TrainerService(IGenericRepository<Trainer> trainerRepo,
                              IGenericRepository<Session> SessionRepo)
        {
            _trainerRepo = trainerRepo;
            _sessionRepo = SessionRepo;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var emailExists = await _trainerRepo.AnyAsync(m => m.Email == model.Email, ct);
            var phoneExists = await _trainerRepo.AnyAsync(m => m.Phone == model.Phone, ct);
            if (emailExists || phoneExists)
            {
                return false;
            }

            var entity = new Trainer()
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Address = new Address() { BuildingNumber = model.BuildingNumber, Street = model.Street, City = model.City },
                Gender = model.Gender,
                DateOfBirth = model.DateOfBirth!.Value,
                Specialities = model.Specialities,
                
            };
            var result = await _trainerRepo.AddAsync(entity, ct);
            return result > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct : ct);
            var trainerViewModels = trainers.Select(t => new TrainerViewModel()
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Gender = t.Gender.ToString(),
                DateOfBirth = t.DateOfBirth.ToShortDateString(),
                Specialities = t.Specialities.ToString(),
                Address = $"{t.Address.BuildingNumber} {t.Address.Street}, {t.Address.City}"
            });
            return trainerViewModels;
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetByIdAsync(trainerId, ct);
            return trainer == null ? null : new TrainerViewModel()
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Gender = trainer.Gender.ToString(),
                DateOfBirth = trainer.DateOfBirth.ToShortDateString(),
                Specialities = trainer.Specialities.ToString(),
                Address = $"{trainer.Address.BuildingNumber} {trainer.Address.Street}, {trainer.Address.City}"
            };

        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = _trainerRepo.GetByIdAsync(trainerId, ct).Result;
            return trainer is null ? null : new TrainerToUpdateViewModel()
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialities = trainer.Specialities,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City
            };
        }

        public async Task<bool> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetByIdAsync(trainerId, ct);
            if (trainer is null) return false;
            var hasFutureSessions = await _sessionRepo.AnyAsync(s => s.TrainerId == trainerId && s.StartDate > DateTime.Now, ct);
            if (hasFutureSessions) return false;
            var result = await _trainerRepo.DeleteAsync(trainer, ct);
            return result > 0;
        }

        public async Task<bool> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetByIdAsync(trainerId, ct);
            if (trainer is null)
                return false;

            var emailExists = await _trainerRepo.AnyAsync(m => m.Email == model.Email && m.Id != trainerId, ct);
            var phoneExists = await _trainerRepo.AnyAsync(m => m.Phone == model.Phone && m.Id != trainerId, ct);
            if (emailExists || phoneExists)
            {
                return false;
            }

            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Specialities = model.Specialities;
            trainer.Address.BuildingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Street;
            trainer.Address.City = model.City;
            trainer.UpdatedAt = DateTime.Now;

            var result = await _trainerRepo.UpdateAsync(trainer, ct);
            return result > 0;
        }
    }
}
