using WebApplication1.Models;

namespace WebApplication1.Repos.MemberRepos
{
    public interface IMemberRepo
    {
        Task<IEnumerable<Member>> GetAllMembersAsync();
        Task<bool> EmailExistsAsync(string email);
        Task<bool> PhoneExistsAsync(string phone);
        Task AddAsync(Member member);
        Task SaveChangesAsync();
        Task<Member?> GetMemberByIdAsync(int id);
    }
}
