using AutoMapper;
using GymManagementSystem.BLL.ViewModels.BookingViewModels;
using GymManagementSystem.BLL.ViewModels.MembershipViewModels;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using GymManagementSystem.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapSession();
            MapMembership();
            MapBooking();

        }

        private void MapMember()
        {
            CreateMap<CreateMemberViewModel, Member>()
                            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                            {
                                BuildingNumber = src.BuildingNumber,
                                Street = src.Street,
                                City = src.City,
                            })).ForMember(dest => dest.HealthRecord, opt => opt.MapFrom(src => src.HealthRecordViewModel));
            CreateMap<HealthRecordViewModel, HealthRecord>()
                .ReverseMap();

            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} {src.Address.Street}, {src.Address.City}"));

            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<MemberToUpdateViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.Photo, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address = new Address();
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });
        }
        private void MapSession() 
        {
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, UpdateSessionViewModel>().ReverseMap();
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.AvailableSlots, opt => opt.Ignore());
            CreateMap<Category, CategorySelectViewModel>();
            CreateMap<Trainer, TrainerSelectViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Name));
        }

        private void MapMembership()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dest => dest.MemberName,options => options.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.StartDate, options => options.MapFrom(x => x.CreatedAt));

            CreateMap<CreateMembershipViewModel, Membership>()
                .ForMember(dest => dest.CreatedAt, options => options.MapFrom(src => src.StartDate ?? DateTime.Now));

            CreateMap<Member, MemberSelectDropdownViewModel>();
            CreateMap<Plan, PlanSelectDropdownViewModel>();

        }

        private void MapBooking()
        {
            CreateMap<Booking, MemberForSessionViewModel>()
                .ForMember(dest => dest.MemberName, options => options.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.BookingDate, options => options.MapFrom(src => src.CreatedAt.ToString("yyyy-MM-dd HH:mm")));

            CreateMap<CreateBookingViewModel, Booking>()
                .ForMember(dest => dest.CreatedAt, options => options.MapFrom(src => DateTime.Now));
        }
    }
}
