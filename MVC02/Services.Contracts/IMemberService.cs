using MVC02.ViewModels.MemberViewModels;

namespace MVC02.Services.Contracts
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task <MemberDetailsViewModel?> GetMemberDetailsWithPlan(int id, CancellationToken ct = default);


    }
}
