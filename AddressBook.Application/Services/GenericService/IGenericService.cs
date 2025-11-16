using Address_Book.Application.Models;
using Address_Book.Application.Pagination;

namespace Address_Book.Application.Services.GenericService
{
    public interface IGenericService<TEntity, TKey, TDTO, TGetDTO>
    {
        Task<OperationResult> AddWithSaveAsync(TDTO DTO);
        Task<OperationResult<TGetDTO?>> AddWithSaveAndReturnAsync(TDTO DTO, params string[] includesValues);

        Task<OperationResult> UpdateAsync(TKey id, TDTO DTO);
        Task<OperationResult> DeleteWithSaveAsync(TKey id);
        Task<OperationResult<List<TGetDTO>?>> GetAllAsync();
        Task<OperationResult<TEntity?>> GetByIdWithIncludesAsync(TKey id, params string[] includesValues);
        Task<OperationResult<TGetDTO?>> GetByIdAsync(TKey id);
        Task<OperationResult<PaginationResult<TGetDTO>?>> GetPagedListAsync(IPageParam? pageParam);
    }
}
