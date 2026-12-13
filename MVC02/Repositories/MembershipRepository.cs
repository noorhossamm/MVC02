using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.RepositoriesContracts;
using System.Linq.Expressions;

namespace MVC02.Repositories
{
    public class MembershipRepository :GenericRepository<Membership>, IMembershipRepository
    {
 
        public MembershipRepository(GymDbContext dbContext): base(dbContext)
        {
          
        }
        public async Task<IEnumerable<Membership>> GetAllMembershipsWithPlanAndMemberAsync(CancellationToken ct)
        {
            return await _dbContext.Memberships.Include(ms=>ms.Plan)
                                              .Include(ms=>ms.Member)
                                              .OrderBy(ms=>ms.StartDate)
                                              .ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestMembershipEndDate(int memberId, CancellationToken ct)
        {
            return await _dbContext.Memberships
                .Where(ms => ms.MemberId == memberId && ms.EndDate > DateTime.Now)
                .MaxAsync(ms=>(DateTime?)ms.EndDate);
        }
    }
}
