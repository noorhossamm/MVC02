using MVC02.Entities;
using System.Linq.Expressions;

namespace MVC02.RepositoriesContracts
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership,bool>> predicate , CancellationToken ct);

    }
}
