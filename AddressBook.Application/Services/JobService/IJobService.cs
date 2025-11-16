using Address_Book.Application.DTOs.Job;
using Address_Book.Application.Services.GenericService;
using Address_Book.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Address_Book.Application.Services.JobService
{
    public interface IJobService: IGenericService<Job, int , JobDTO, JobGetDTO>, IGenericUniqueName<Job, int>
    {

    }
}
