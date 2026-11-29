using AutoMapper;
using GymManagementSystem.BLL.Helpers;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MembershipViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MembershipService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _unitOfWork.MembershipRepository.GetMembershipsWithMembersAndPlansAsync(m => m.EndDate > DateTime.Now, ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<Result> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            var memberExists = await _unitOfWork.GetRepository<Member>().AnyAsync(m => m.Id == model.MemberId, ct);
            if (!memberExists)
                return Result.NotFound("Member not found");

            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(model.PlanId, ct);
            if (plan is null)
                return Result.NotFound("Plan not found");

            if (!plan.IsActive)
                return Result.Fail("Plan is not active");

            var hasActive = await _unitOfWork.MembershipRepository.AnyAsync(m => m.MemberId == model.MemberId && m.EndDate > DateTime.Now, ct);
            if (hasActive)
                return Result.Fail("Member already has an active membership");

            var entity = _mapper.Map<Membership>(model);
            entity.EndDate = entity.CreatedAt.AddDays(plan.DurationDays);

            _unitOfWork.MembershipRepository.Add(entity);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to create membership");


        }

        public async Task<Result> DeleteActiveMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var active = await _unitOfWork.MembershipRepository.FirstOrDefault(m => m.MemberId == memberId && m.EndDate > DateTime.Now, ct: ct);
            if (active is null)
                return Result.NotFound("This member has no active membership");

            _unitOfWork.MembershipRepository.Delete(active);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to delete membership");

        }

        

        public async Task<IEnumerable<MemberSelectDropdownViewModel>> GetMembersForDropdownAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(false, ct);
            return _mapper.Map<IEnumerable<MemberSelectDropdownViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectDropdownViewModel>> GetPlansForDropdownAsync(CancellationToken ct = default)
        {
            var plans = await _unitOfWork.GetRepository<Plan>().GetAllAsync(false, ct);
            return _mapper.Map<IEnumerable<PlanSelectDropdownViewModel>>(plans.Where(p => p.IsActive));
        }
    }
}
