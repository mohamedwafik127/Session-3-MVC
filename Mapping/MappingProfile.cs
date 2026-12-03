using AutoMapper;
using WebApplication1.Models;
using WebApplication1.ViewModels.Member;
using WebApplication1.ViewModels.Plans;

namespace WebApplication1.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Plan, PlanViewModel>();

            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Name));

            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(d => d.ID, o => o.Ignore())
                .ForMember(d => d.Name, o => o.Ignore());

            CreateMap<Member, MemberViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));
            CreateMap<MemberShip, MemberMembershipViewModel>()
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name));

            CreateMap<Member, MemberViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City))
                .ForMember(d => d.Memberships, o => o.MapFrom(s => s.MemberShips.OrderByDescending(ms => ms.StartDate)));
        }
    }
}