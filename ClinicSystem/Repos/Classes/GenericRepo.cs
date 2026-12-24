using ClinicSystem.Data.Context;
using ClinicSystem.Data.Entities;
using ClinicSystem.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicSystem.Repos.Classes
{
    public class GenericRepo<TEntity> : IGenericRepo<TEntity> where TEntity : BaseEntity
    {
        private readonly ClinicDbContext _dbContext;
        private readonly ILogger logger;
        private readonly DbSet<TEntity> _Set;

        public GenericRepo(ClinicDbContext dbContext, ILogger<TEntity> logger)
        {
            _dbContext = dbContext;
            this.logger = logger;
            _Set = dbContext.Set<TEntity>();
        }
        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await _Set.AnyAsync(predicate, ct);
        }

        public async Task<int> CreateTAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Add(entity);
            return await SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Remove(entity);
            return await SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllTsAsync(CancellationToken ct = default)
        {
            return await _Set.AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetTbyIdAsync(int id, bool isTracked, CancellationToken ct = default)
        {
            if(isTracked)
            {
                return await _Set.AsTracking().FirstOrDefaultAsync(e => e.Id == id, ct);
            }
            return await _Set.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct);
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }catch(Exception ex)
            {
               logger.LogError(ex, $"Error saving changes in database");
                return 0;
            }
        }
    }
}
