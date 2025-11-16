using Address_Book.Domain.Interfaces;
using Address_Book.Domain.Models.Entities.Base;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Address_Book.Application.Services.GenericService
{

    public class GenericUniqueName<TEntity, TKey> : IGenericUniqueName<TEntity, TKey> where TEntity : class, IBaseEntity<TKey>, IHasName
    {
        protected readonly IGenericRepository<TEntity, TKey> repository;
        public GenericUniqueName(IGenericRepository<TEntity, TKey> repository)
        {
            this.repository = repository;
        }

        public virtual async Task<bool> IsNameUniqueAsync(string name, TKey id = default!)
        {
            try
            {
                // it checks whether the id value is the default value of its type
                bool isNew = EqualityComparer<TKey>.Default.Equals(id, default);
                if (isNew)
                {
                    var count = await repository.GetCountWithFilterAsync(e => e.Name.ToLower() == name.ToLower());
                    return count == 0;
                }
                else
                {
                    var count = await repository.GetCountWithFilterAsync(e => e.Name.ToLower() == name.ToLower() && !e.Id!.Equals(id));
                    return count == 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
