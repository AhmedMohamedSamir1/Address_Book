using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Address_Book.Domain.Models.Entities.Base;

namespace Address_Book.Domain.Common
{
    public class BaseResourceParameters<TEntity> where TEntity : class, IEntity
    {
        const int maxPageSize = 20;
        private int? _pageSize = 4;
        public int? PageNumber { get; set; } = 1;

        public int? PageSize
        {
            get => _pageSize;
            set => _pageSize = value > maxPageSize ? maxPageSize : value;
        }

        public Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? OrderBy { get; set; } = null;
        public Expression<Func<TEntity, bool>>? Filter { get; set; } = null;
        public string[] Includes { get; set; } = Array.Empty<string>();
    }
}
