using MVC02.Entities;
using System.Linq.Expressions;

namespace MVC02.RepositoriesContracts
{
    public interface IMemberRepository : IGenericRepository<Member>
    {

        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, CancellationToken ct);

    }
}
