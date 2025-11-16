using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Address_Book.Application.Pagination
{
    public class PagedList<T> : List<T>
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public bool HasPrevious => CurrentPage > 1;
        public bool HasNext => CurrentPage < TotalPages;
        public PagedList() { }
        public PagedList(List<T> collection) : base(collection) { }
        public PagedList(List<T> items, int count, int pageNumber, int pageSize) : base(items)
        {
            TotalCount = count;
            PageSize = pageSize;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            CurrentPage = pageNumber;
        }
        public static PagedList<T> Create(IQueryable<T> itemsQuery, int count, int? pageNmber, int? pageSize)
        {
            if (pageSize is null || pageNmber is null)
            {
                pageSize = count;
                pageNmber = 1;
            }
            return new PagedList<T>(itemsQuery.ToList(), count, pageNmber.Value, pageSize.Value);
        }
    }
}
