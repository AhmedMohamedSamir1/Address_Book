using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Address_Book.Application.Pagination
{
    public interface IPageParam
    {
        public int? PageNumber { get; set; }
        public string? SearchText { get; set; }
    }
}
