using MVC02.Entities;
using System.Linq.Expressions;

namespace MVC02.RepositoriesContracts
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {

        Task<IEnumerable<Membership>> GetAllMembershipsWithPlanAndMemberAsync(CancellationToken ct);

        Task<DateTime?> GetLatestMembershipEndDate(int memberId, CancellationToken ct);
    }
}
