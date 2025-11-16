using Address_Book.Application.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace Address_Book.Application.PageParams
{
    public class AddressBookParams: PageParam, IPageParam
    {
        public AddressBookSearchType? AddressBookSearchType { get; set; } = PageParams.AddressBookSearchType.FullName;
        public DateOnly? From {  get; set; }
        public DateOnly? To {  get; set; }
    }
}
