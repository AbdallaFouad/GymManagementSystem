using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.PlanViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IGenericRepository<Plan> _planRepo;
        private readonly IGenericRepository<Membership> _membershipRepo;

        public PlanService(IGenericRepository<Plan> planRepo,
            IGenericRepository<Membership> membershipRepo)
        {
            _planRepo = planRepo;
            _membershipRepo = membershipRepo;
        }


        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllAsync(ct: ct);
            var plansViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                IsActive = p.IsActive,
                DurationDays = p.DurationDays,
                Description = p.Description,
                Price = p.Price
            });
            return plansViewModel;
        }

        public async Task<PlanViewModel> GetPlanByIdAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(planId, ct);
            return plan is null ? null : new PlanViewModel() 
            {
                Id = plan.Id,
                Name = plan.Name,
                IsActive = plan.IsActive,
                DurationDays = plan.DurationDays,
                Description = plan.Description,
                Price = plan.Price
            };
        }

        public async Task<UpdatePlanViewModel> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive) return null;
            if (await HasActiveMembershipAsync(planId, ct)) return null;
            return new UpdatePlanViewModel() 
            {
                PlanName = plan.Name,
                DurationDays = plan.DurationDays,
                Description = plan.Description,
                Price = plan.Price
            };
        }

        public async Task<bool> ToogleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(planId ,ct );
            if (plan is null) return false;
            if (plan.IsActive && await HasActiveMembershipAsync(planId, ct))
                return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            var result = await _planRepo.UpdateAsync(plan, ct);
            return result > 0;
        }

        public async Task<bool> UpdatePLanAsync(int planId, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive) return false;
            if (await HasActiveMembershipAsync(planId, ct)) return false;

            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.UpdatedAt = DateTime.Now;
            var result = await _planRepo.UpdateAsync(plan, ct);
            return result > 0;
        }
        #region HelperMethods
        private async Task<bool> HasActiveMembershipAsync(int planId, CancellationToken ct) 
        {
            return await _membershipRepo.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now);
        }
        #endregion
    }
}
