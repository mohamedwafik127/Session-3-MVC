using WebApplication1.ViewModels.Member;

namespace WebApplication1.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync();
        Task<string?> CreateMemberAsync(MemberViewModel model);
        Task<MemberViewModel?> GetMemberByIdAsync(int id);
    }
}
