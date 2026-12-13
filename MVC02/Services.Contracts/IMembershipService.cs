using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using MVC02.ViewModels.MembershipViewModels;

namespace MVC02.Services.Contracts
{
    public interface IMembershipService
    {
        public Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct=default);

        public Task<IEnumerable<PlanSelectListViewModel>> GetAllPlanForDropDownAsync(CancellationToken ct=default);

        public Task<IEnumerable<MemberSelectListViewModel>> GetAllMemberForDropDownAsync(CancellationToken ct=default);

        public Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct);

        public Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default);

    }
}
