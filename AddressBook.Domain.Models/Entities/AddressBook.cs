using Address_Book.Domain.Models.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace Address_Book.Domain.Models.Entities
{
    public class AddressBook: BaseEntity<int>
    {
        public string FullName { get; set; }

        [ForeignKey("Job")]
        public int JobId { get; set; }

        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public string MobileNumber { get; set;  }
        public DateOnly DateOfBirth { get; set; }

        public string Address { get; set;  }
        public string Email { get; set; }
        public string ImagePath { get; set; }
        public string ImagePublicId { get; set; }

        public int Age { get; set; }

        public Job Job { get; set; }
        public Department Department { get; set; }
    }
}
