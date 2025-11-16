using Address_Book.Domain.Models.Entities.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Address_Book.Domain.Models.Entities
{
    public class Job: BaseEntity<int>, IHasName
    {
        public string Name { get; set; }
        public List<AddressBook> AddressesBooks { get; set; }

    }
}
