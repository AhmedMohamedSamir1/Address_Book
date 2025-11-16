using Address_Book.Application.DTOs.Department;
using Address_Book.Application.Pagination;
using Address_Book.Application.Services.GenericService;
using Address_Book.Domain.Common;
using Address_Book.Domain.Interfaces;
using Address_Book.Domain.Models.Entities;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Address_Book.Application.Services.DepartmentService
{
    public class DepartmentSerivce : GenericService<Department, int, DepartmentDTO, DepartmentGetDTO>, IDepartmentService
    {
        private readonly IGenericUniqueName<Department, int> genericUniqueName;
        public DepartmentSerivce(IGenericRepository<Department, int> genericRepository, IMapper mapper, IGenericUniqueName<Department, int> genericUniqueName) : base(genericRepository, mapper)
        {
            this.genericUniqueName = genericUniqueName;
        }

        public Task<bool> IsNameUniqueAsync(string name, int id = 0)
        {
            return this.genericUniqueName.IsNameUniqueAsync(name, id);
        }

        public override BaseResourceParameters<Department> CreatePaginationParams(IPageParam? pageParam)
        {
            BaseResourceParameters<Department> baseResourceParameters = new()
            {
                PageNumber = pageParam!.PageNumber == null || pageParam.PageNumber <= 0 ? 1 : pageParam!.PageNumber,
                Filter = department=> string.IsNullOrEmpty(pageParam.SearchText) || department.Name.ToLower().Contains(pageParam.SearchText)
            };
            return baseResourceParameters;
        }
    }
}
