using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Address_Book.Domain.Models.Entities.Base;

namespace Address_Book.Application.Services.GenericService
{
    public interface IGenericUniqueName<TEntity, TKey> where TEntity : class, IBaseEntity<TKey>, IHasName
    {
        Task<bool> IsNameUniqueAsync(string name, TKey id = default);
    }
}
