using Address_Book.Application.DTOs.AddressBook;
using Address_Book.Application.DTOs.Department;
using Address_Book.Application.Models;
using Address_Book.Application.Services.GenericService;
using Address_Book.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Address_Book.Application.Services.AddressBookService
{

    public interface IAddressBookService : IGenericService<AddressBook, int, AddressBookDTO, AddressBookGetDTO>
    {
        Task<OperationResult<string>> ExportData();

        Task<bool> IsFullNameUniqueAsync(string name, int id = 0);
        Task<bool> IsEmailUniqueAsync(string email, int id = 0);
        Task<bool> IsPhoneUniqueAsync(string phone, int id = 0);

    }
}
