using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.RepositoriesContracts;
using System.Linq.Expressions;

namespace MVC02.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly GymDbContext _dbContext;
        protected readonly DbSet<TEntity> _dbSet;

        public GenericRepository(GymDbContext dbcontext)
        {
            _dbContext = dbcontext;
            _dbSet= _dbContext.Set<TEntity>();
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbSet.AsNoTracking().ToListAsync(ct);
        }

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbSet.Add(entity);
            return await SaveAllAsync();
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
           return await _dbSet.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbSet.Remove(entity);
            return await SaveAllAsync();
        }

        public async Task<TEntity?> FirstOrDefault(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ? _dbSet.FirstOrDefaultAsync(predicate, ct) 
                : _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
           return await SaveAllAsync();
        }


        private async Task<int> SaveAllAsync()
        {
            try
            {
                return await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;

            }
        }
    }
}
