using Address_Book.Application.Models;
using Address_Book.Application.Pagination;
using Address_Book.Domain.Common;
using Address_Book.Domain.Interfaces;
using Address_Book.Domain.Models.Entities.Base;
using AutoMapper;

namespace Address_Book.Application.Services.GenericService
{
    public abstract class GenericService<TEntity, TKey, TDTO, TGetDTO>: IGenericService<TEntity,TKey, TDTO, TGetDTO>  where TEntity : class, IBaseEntity<TKey>
    {
        protected readonly IMapper mapper;
        
        protected readonly IGenericRepository<TEntity, TKey> genericRepository;
        public GenericService(IGenericRepository<TEntity, TKey> genericRepository, IMapper mapper)
        {
            this.genericRepository = genericRepository;
            this.mapper = mapper;
        }
        
        public virtual async Task<OperationResult> AddWithSaveAsync(TDTO DTO)
        {
            try
            {
                var entity = mapper.Map<TEntity>(DTO);
                await genericRepository.AddWithSaveAsync(entity);
                return OperationResult.Ok();
            }
            catch(Exception ex)
            {
                return OperationResult.Fail($"failed operation: {ex.Message}");
            }
        }
        
        public virtual async Task<OperationResult<TGetDTO?>> AddWithSaveAndReturnAsync(TDTO DTO, params string[] includesValues)
        {
            try
            {
                var entity = mapper.Map<TEntity>(DTO);
                var ReturnedEntity = await genericRepository.AddWithSaveAndReturnAsync(entity, includesValues);
                if (ReturnedEntity == null)
                    return OperationResult<TGetDTO?>.Fail("the returned entity is null");
                return OperationResult<TGetDTO?>.Ok(mapper.Map<TGetDTO>(ReturnedEntity));
            }
            catch (Exception ex)
            { 
                return OperationResult<TGetDTO?>.Fail($"failed operation: {ex.Message}");
            }
        }
        
        public virtual async Task<OperationResult> UpdateAsync(TKey id, TDTO DTO)
        {
            try
            {
                var entity = await genericRepository.GetByIdAsync(id);
                if (entity == null)
                    return OperationResult.Fail("Entity not found");

                mapper.Map(DTO, entity);
                await genericRepository.UpdateWithSaveAsync(entity);
                return OperationResult.Ok();
            }
            catch(Exception ex)
            {
                return OperationResult.Fail($"failed operation: {ex.Message}");
            }
        }
        
        public virtual async Task<OperationResult> DeleteWithSaveAsync(TKey id)
        {
            try
            {
                var entity = await genericRepository.GetByIdAsync(id);
                if (entity == null)
                    return OperationResult.Fail($"Entity not found");

                await genericRepository.DeleteWithSaveAsync(entity);
                return OperationResult.Ok();
            }
            catch(Exception ex)
            {
                return OperationResult.Fail($"failed operation: {ex.Message}");

            }
        }
        
        public virtual async Task<OperationResult<TEntity?>> GetByIdWithIncludesAsync(TKey id, params string[] includesValues)
        {
            try
            {
                var entity =  await genericRepository.GetByIdAndIncludeAsync(id!, includesValues);
                if (entity == null)
                    return OperationResult<TEntity?>.Fail("Entity is not found");

                return OperationResult<TEntity?>.Ok(entity);
            }
            catch (Exception ex)
            {
                return OperationResult<TEntity?>.Fail($"failed operation: {ex.Message}");
            }
        }
        
        public virtual async Task<OperationResult<List<TGetDTO>?>> GetAllAsync() 
        {
            try
            {
                var entities = await genericRepository.ListAllAsync();
                var res = mapper.Map<List<TGetDTO>>(entities);
                return OperationResult<List<TGetDTO>?>.Ok(res);
            }
            catch(Exception ex)
            {
                return OperationResult<List<TGetDTO>?>.Fail($"failed operation: {ex.Message}");
            }
        }
        
        public virtual async Task<OperationResult<TGetDTO?>> GetByIdAsync(TKey id)
        {
            try
            {
                var entity = await genericRepository.GetByIdAsync(id);
                if (entity == null)
                    return OperationResult<TGetDTO?>.Fail("Entity not found");

                return OperationResult<TGetDTO?>.Ok(mapper.Map<TGetDTO>(entity));
            }
            catch (Exception ex)
            {
                return OperationResult<TGetDTO?>.Fail($"failed operation: {ex.Message}");
            }
        }
        
        public virtual async Task<OperationResult<PaginationResult<TGetDTO>?>> GetPagedListAsync(IPageParam? pageParam)
        {
            try
            {
                var paginationParam = CreatePaginationParams(pageParam);
                var result = await GetPagedListInternalAsync(paginationParam);
                return OperationResult<PaginationResult<TGetDTO>?>.Ok(result);
            }
            catch (Exception ex)
            {
                return OperationResult<PaginationResult<TGetDTO>?>.Fail($"failed operation: {ex.Message}");
            }
        }
        
        public virtual BaseResourceParameters<TEntity> CreatePaginationParams(IPageParam? pageParam)
        {
            var paginationParam = new BaseResourceParameters<TEntity>
            {
                PageNumber = pageParam!.PageNumber == null || pageParam.PageNumber <= 0 ? 1 : pageParam!.PageNumber,
            };
            return paginationParam;
        }
        
        public virtual async Task<PaginationResult<TGetDTO>?> GetPagedListInternalAsync(BaseResourceParameters<TEntity> paginationParam)
        {
            var result = await genericRepository.GetPagedListAsync(paginationParam);
            var pagedResult =  PagedList<TEntity>.Create(result.Collection, result.EntityTotalCount, paginationParam.PageNumber, paginationParam.PageSize);
            return mapper.Map<PaginationResult<TGetDTO>>(pagedResult);
        }

    }
}
