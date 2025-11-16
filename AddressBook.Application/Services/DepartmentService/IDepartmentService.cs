using Address_Book.Application.DTOs.Department;
using Address_Book.Application.Services.GenericService;
using Address_Book.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Address_Book.Application.Services.DepartmentService
{
    public interface IDepartmentService: IGenericService<Department, int , DepartmentDTO, DepartmentGetDTO>, IGenericUniqueName<Department, int>
    {

    }
}
