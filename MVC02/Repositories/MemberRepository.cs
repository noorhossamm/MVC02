using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.RepositoriesContracts;

namespace MVC02.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
           _dbContext = dbContext;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, CancellationToken ct)
        {
            return await _dbContext.Members.AsNoTracking()
                                           .Include(m=>m.MemberSubscriptions
                                           .Where(ms=>ms.EndDate>DateTime.Now)
                                           .OrderBy(ms=>ms.StartDate)
                                           .Take(1))
                                           .ThenInclude(m=>m.Plan)
                                           .FirstOrDefaultAsync(m=>m.Id==id,ct);
            
        }
    }
}
