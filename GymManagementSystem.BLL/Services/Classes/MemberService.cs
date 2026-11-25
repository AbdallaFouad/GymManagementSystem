using AutoMapper;
using GymManagementSystem.BLL.Services.AttachmentService;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using IMemberService = GymManagementSystem.BLL.Services.Interfaces.IMemberService;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
      
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IUnitOfWork unitOfWork, IMapper mapper, IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }
       
        

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var repo = _unitOfWork.GetRepository<Member>();
            var emailExists = await repo.AnyAsync(m => m.Email == model.Email, ct);
            var phoneExists = await repo.AnyAsync(m => m.Phone == model.Phone, ct);

            if (emailExists || phoneExists)
            {
                return false;
            }
            var photo = await _attachmentService.UploadAsync(model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, "MemberPhotos", ct);
            if (string.IsNullOrEmpty(photo))
                return false;
            
            var member = _mapper.Map<CreateMemberViewModel, Member>(model);
            member.Photo = photo;

            repo.Add(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            if (result == 0)
            {
                _attachmentService.Delete(photo, "MemberPhotos");
                return false;
            }
            return true;

        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);
            if (!members.Any()) 
            {
                return [];
            }
            var memberViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);

            return memberViewModels;
        }

        public async Task<MemberViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member == null)
            {
                return null;
            }
            var memberViewModel = _mapper.Map<MemberViewModel>(member);
            var membership = await _unitOfWork.GetRepository<Membership>().FirstOrDefault(m => m.MemberId == memberId && m.EndDate > DateTime.Now, ct: ct );
            if (membership is not null)
            {
                var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(membership.PlanId, ct);
                memberViewModel.PlanName = plan?.Name!;
                memberViewModel.MembershipStartDate = membership.CreatedAt.ToShortDateString();
                memberViewModel.MembershipEndDate = membership.EndDate.ToShortDateString();

            }
            return memberViewModel;


        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberId, CancellationToken ct = default)
        {
            var healthRecord = await _unitOfWork.GetRepository<HealthRecord>().FirstOrDefault(hr => hr.MemberId == memberId, ct: ct);
            if (healthRecord is null)
             return null;
            
            return _mapper.Map<HealthRecordViewModel>(healthRecord);
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().FirstOrDefault(m => m.Id == memberId, ct: ct);

            if (member is null)
                return null;
            return _mapper.Map<MemberToUpdateViewModel>(member);
        }

     

        public async Task<bool> UpdateMemberDetailsAsync(int memberId, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member is null)
                return false;

            var emailExists = await _unitOfWork.GetRepository<Member>().AnyAsync(m => m.Email == model.Email && m.Id != memberId, ct);
            var phoneExists = await _unitOfWork.GetRepository<Member>().AnyAsync(m => m.Phone == model.Phone && m.Id != memberId, ct);
            if (emailExists || phoneExists)
            {
                return false;
            }
            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Address.BuildingNumber = model.BuildingNumber;
            member.Address.Street = model.Street;
            member.Address.City = model.City;
            member.UpdatedAt = DateTime.Now;

            _unitOfWork.GetRepository<Member>().Update(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }
        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member is null)
                return false;
            var futureSessions = await _unitOfWork.GetRepository<Booking>().AnyAsync(B => B.MemberId == memberId && B.Session.StartDate > DateTime.Now, ct);
            if (futureSessions)
                return false;
            _unitOfWork.GetRepository<Member>().Delete(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            if (result > 0)
            {
                if (!string.IsNullOrEmpty(member.Photo))
                    _attachmentService.Delete(member.Photo, "MemberPhotos");
                    return true;
            }
            return false;
        }
    }
}
