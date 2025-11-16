using Address_Book.Application.DTOs.Job;
using Address_Book.Application.Pagination;
using Address_Book.Application.Services.GenericService;
using Address_Book.Domain.Common;
using Address_Book.Domain.Interfaces;
using Address_Book.Domain.Models.Entities;
using Address_Book.Domain.Models.Entities.Base;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Address_Book.Application.Services.JobService
{
    public class JobService : GenericService<Job, int, JobDTO, JobGetDTO>,  IJobService
    {
        private readonly IGenericUniqueName<Job, int> genericUniqueName;
        public JobService(IGenericRepository<Job, int> genericRepository, IMapper mapper, IGenericUniqueName<Job, int> genericUniqueName) : base(genericRepository, mapper)
        {
            this.genericUniqueName = genericUniqueName;
        }

        public Task<bool> IsNameUniqueAsync(string name, int id = 0)
        {
            return genericUniqueName.IsNameUniqueAsync(name, id);
        }

        public override BaseResourceParameters<Job> CreatePaginationParams(IPageParam? pageParam)
        {

            var paginationParam = new BaseResourceParameters<Job>
            {
                PageNumber = pageParam!.PageNumber == null || pageParam.PageNumber <= 0 ? 1 : pageParam!.PageNumber,
                Filter = j => string.IsNullOrEmpty(pageParam.SearchText) || j.Name.ToLower().Contains(pageParam.SearchText)
            };
            return paginationParam;

        }
    }
}
