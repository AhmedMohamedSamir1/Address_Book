using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Address_Book.Application.DTOs.AddressBook
{
    public class AddressBookDTO
    {
        public string FullName { get; set; }
        public string MobileNumber { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public IFormFile Image { get; set; }
        public int Age { get; set; }
        public int JobId { get; set; }
        public int DepartmentId { get; set; }
    }
}
