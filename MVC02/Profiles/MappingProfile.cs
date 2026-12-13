using AutoMapper;
using AutoMapper.Execution;
using Microsoft.Extensions.Options;
using MVC02.Entities;
using MVC02.ViewModels.MembershipViewModels;
using MVC02.ViewModels.MemberViewModels;
using System.Security.Policy;
using Member = MVC02.Entities.Member;

namespace MVC02.Profiles
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMembership();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>();

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"))
                .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStartDate, options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipEndDate, options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipStatus, options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().Status : null));


            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
               .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
               .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City))
               .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>().AfterMap((src, dest) =>
            {
                dest.Address.City = src.City;
                dest.Address.BuildingNumber = src.BuildingNumber;
                dest.Address.Street = src.Street;
            }
            );

        }

        private void MapMembership()
        {
            CreateMap<Membership, MembershipViewModel>();
            CreateMap<Member,MemberSelectListViewModel>();
            CreateMap<Plan,PlanSelectListViewModel>();
        }
    }
}
