using System.Linq.Expressions;
using Address_Book.Domain.Common;
using Address_Book.Domain.Models.Entities.Base;
using Microsoft.EntityFrameworkCore.Storage;

namespace Address_Book.Domain.Interfaces
{

    public interface IGenericRepository<TEntity, TKey> : IGenericRepository where TEntity : class, IBaseEntity<TKey>
    {
        Task AddAsync(TEntity entity);
        Task AddWithSaveAsync(TEntity entity);
        Task<TEntity?> AddWithSaveAndReturnAsync(TEntity entity, params string[] includesValues);
        Task AddRangeAsync(IEnumerable<TEntity> entities);
        Task<bool> HasAnyRecordAsync();
        Task<bool> Exists(Expression<Func<TEntity, bool>> condition);
        Task<int> GetCountAsync();
        Task<int> GetCountWithFilterAsync(Expression<Func<TEntity, bool>> filter = null);

        void Delete(TEntity entity);
        Task DeleteWithSaveAsync(TEntity entity);
        void DeleteRange(IEnumerable<TEntity> entities);
        void DeleteRange(params TEntity[] entities);

        Task<TEntity?> GetByIdAsync(TKey id);
        Task<TEntity?> GetByIdAsync(params object[] keyValues);
        Task<TEntity?> GetByIdAndIncludeAsync(TKey id, params string[] includesValues);

        Task<(IQueryable<TEntity> Collection, int EntityTotalCount)> GetPagedListAsync(BaseResourceParameters<TEntity> resourceParameters);

        Task<TEntity?> GetFirst(params string[] includesValues);
        
        Task<TEntity?> GetFirst(Expression<Func<TEntity, bool>> predicate, params string[] includesValues);

        Task<IReadOnlyList<TEntity>> ListAllAsync(params string[] expression);

        Task<IReadOnlyList<TEntity>> ListAllAsync(
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            params string[] expression);
        Task<IReadOnlyList<TEntity>> ListAllAsync(
            Expression<Func<TEntity, bool>> SearchQuery,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            params string[] expression);

        void Update(TEntity entity);
        Task UpdateWithSaveAsync(TEntity entity);
        Task<TEntity> UpdateWithSaveAndReturnAsync(TEntity entity, params string[] includesValues);

        void UpdateRangeAsync(IEnumerable<TEntity> entity);

        void Attach(TEntity entity);
        void Attach(List<TEntity> entities);

    }

    public interface IGenericRepository
    {
        Task<bool> SaveAsync();
        void ClearChangeTracker();

        Task<IDbContextTransaction> BeginTransactionAsync();

    }
}
