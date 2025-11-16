using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Address_Book.Application.Pagination
{
    public class PageParam : IPageParam
    {
        public int? PageNumber { get; set; }
        public string? SearchText { get; set; }
        //public DateTime? FromDate { get; set; }
        //public DateTime? ToDate { get; set; }
    }
}
