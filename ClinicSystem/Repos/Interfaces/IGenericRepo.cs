using ClinicSystem.Data.Entities;
using System.Linq.Expressions;

namespace ClinicSystem.Repos.Interfaces
{
    public interface IGenericRepo<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllTsAsync(CancellationToken ct = default);
        Task<TEntity?> GetTbyIdAsync(int id,bool isTracked = false, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
        Task<int> CreateTAsync(TEntity entity, CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
