using Address_Book.Domain.Models.Entities.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Address_Book.Infrastructure.Extensions
{
    public static class IQueryableExtension
    {
        public static IQueryable<T> IncludeExpression<T>(this IQueryable<T> query, params string[] includesValues) where T : class, IEntity
        {
            foreach (var include in includesValues)
            {
                query = query.Include(include.Trim());
            }
            return query;
        }
    }
}
