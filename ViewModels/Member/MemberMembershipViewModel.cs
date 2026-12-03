namespace WebApplication1.ViewModels.Member
{
    public class MemberMembershipViewModel
    {
        public string PlanName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string Status =>
            EndDate <= DateTime.Now ? "Expired" :
            StartDate > DateTime.Now ? "Upcoming" : "Active";
    }
}
