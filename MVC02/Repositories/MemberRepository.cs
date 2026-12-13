using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.RepositoriesContracts;
using System.Linq.Expressions;

namespace MVC02.Repositories
{
    public class MemberRepository :GenericRepository<Member>, IMemberRepository
    {
        public MemberRepository(GymDbContext dbContext): base(dbContext)
        {
        }

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, CancellationToken ct)
        {
            return await _dbContext.Members.AsNoTracking()
                                           .Include(m => m.MemberSubscriptions
                                           .Where(ms => ms.EndDate > DateTime.Now)
                                           .OrderBy(ms => ms.StartDate)
                                           .Take(1))
                                           .ThenInclude(m => m.Plan)
                                           .FirstOrDefaultAsync(m => m.Id == id, ct);

        }

    }
}
