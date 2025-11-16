using Address_Book.Application.Models;
using Designy.Application.AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using Address_Book.Application.Services.GenericService;
using Address_Book.Application.FluentValidator;
using FluentValidation;
using Address_Book.Application.Services.JobService;
using Address_Book.Application.Services.DepartmentService;
using Address_Book.Application.Services.AddressBookService;
using Address_Book.Application.Services.MediaService;
using Designy.Application.Services.CloudinaryService;

namespace Address_Book.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection Services, IConfiguration configuration)
        {
            Services.AddAutoMapper(typeof(MappingProfiles));

             Services.AddValidatorsFromAssembly(typeof(JobValidator).Assembly);
            
            Services.AddScoped(typeof(IGenericUniqueName<,>), typeof(GenericUniqueName<,>));
            Services.AddScoped<IJobService, JobService>();
            Services.AddScoped<IDepartmentService, DepartmentSerivce>();
            Services.AddScoped<IAddressBookService, AddressBookService>();
            Services.AddScoped<IMediaService, CloudinaryService>();
            Services.Configure<CloudinarySetting>(configuration.GetSection("CloudinarySetting"));

            return Services;

        }

    }
}
