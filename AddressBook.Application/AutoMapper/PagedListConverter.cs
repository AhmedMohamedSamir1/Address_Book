using Address_Book.Application.Pagination;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Designy.Application.AutoMapper
{
    public class PagedListConverter<Src, Dst> : ITypeConverter<PagedList<Src>, PaginationResult<Dst>>
    {
        public PaginationResult<Dst> Convert(PagedList<Src> source, PaginationResult<Dst> destination, ResolutionContext context)
        {
            var destList = context.Mapper.Map<List<Dst>>(source); // this to convert from tag to tagGetDTO
            var convertedList = new PaginationResult<Dst>() { Items = destList };

            convertedList.Items = destList;
            convertedList.TotalPages = source.TotalPages;
            convertedList.CurrentPage = source.CurrentPage;
            convertedList.PageSize = source.PageSize;
            convertedList.TotalCount = source.TotalCount;
            convertedList.HasPrevious = source.HasPrevious;
            convertedList.HasNext = source.HasNext;
            return convertedList;
        }
    }
}
