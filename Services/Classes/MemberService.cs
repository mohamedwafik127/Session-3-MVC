using AutoMapper;
using WebApplication1.Models;
using WebApplication1.Repos.MemberRepos;
using WebApplication1.Services.Interfaces;
using WebApplication1.ViewModels.Member;

namespace WebApplication1.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepo memberRepo;
        private readonly IMapper mapper;
        public MemberService(IMemberRepo memberRepo, IMapper mapper)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
        }
        public async Task<string?> CreateMemberAsync(MemberViewModel model)
        {
            var email = model.Email.Trim();
            var phone = model.Phone.Trim();
            if (await memberRepo.EmailExistsAsync(email))
            {
                return "This email is already registered.";
            }
            if (await memberRepo.PhoneExistsAsync(phone))
            {
                return "This phone number is already registered.";
            }
            if (model.DateOfBirth!.Value.Date > DateTime.Today)
            {
                return "Date of birth can't be in the future.";
            }
            var member = new Member
            {
                Name = model.Name.Trim(),
                Email = email,
                Phone = phone,
                DateOfBirth = model.DateOfBirth.Value,
                Gender = model.Gender!.Value,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street.Trim(),
                    City = model.City.Trim()
                }
            };
            await memberRepo.AddAsync(member);
            await memberRepo.SaveChangesAsync();
            return null;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync()
        {
            var members = await memberRepo.GetAllMembersAsync();
            return mapper.Map<IEnumerable<MemberViewModel>>(members);
        }
        public async Task<MemberViewModel?> GetMemberByIdAsync(int id)
        {
            var member = await memberRepo.GetMemberByIdAsync(id);
            return member == null ? null : mapper.Map<MemberViewModel>(member);
        }
    }
}
