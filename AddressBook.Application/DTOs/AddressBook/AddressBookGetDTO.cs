using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Address_Book.Application.DTOs.AddressBook
{
    public class AddressBookGetDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string MobileNumber { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public int JobId { get; set; }
        public string JobName { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string ImagePath { get; set; }
        public string ImagePublicId { get; set; }
    }
}
