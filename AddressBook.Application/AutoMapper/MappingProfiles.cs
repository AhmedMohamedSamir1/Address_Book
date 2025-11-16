using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Address_Book.Application.Pagination;
using Address_Book.Application.DTOs.Job;
using Address_Book.Domain.Models.Entities;
using Address_Book.Application.DTOs.Department;
using Address_Book.Application.DTOs.AddressBook;

namespace Designy.Application.AutoMapper
{
    public class MappingProfiles: Profile
    {
        public MappingProfiles() {

    
            CreateMap(typeof(PagedList<>), typeof(PaginationResult<>))
            .ConvertUsing(typeof(PagedListConverter<,>));


            //CreateMap<CustomerUserDTO, Customer>()
            //    .ForMember(dst => dst.PasswordHash, opt => opt.MapFrom(src => src.Password))
            //    .ForMember(dst => dst.UserName, opt => opt.MapFrom(src => src.Email));

            CreateMap<JobDTO, Job>();
            CreateMap<Job, JobGetDTO>();

            CreateMap<DepartmentDTO, Department>();
            CreateMap<Department, DepartmentGetDTO>();

            CreateMap<AddressBookDTO, AddressBook>();
            CreateMap<AddressBook, AddressBookGetDTO>()
                .ForMember(dst => dst.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
                .ForMember(dst => dst.JobName, opt => opt.MapFrom(src => src.Job.Name));



            //CreateMap<int, Tag>().ConvertUsing(number => new Tag() { Id = number });
            //CreateMap<int, Technology>().ConvertUsing(number => new Technology() { Id = number });
            //CreateMap<int, Category>().ConvertUsing(number => new Category() { Id = number });
            //CreateMap<int, Supplier>().ConvertUsing(number => new Supplier () { Id = number });

            //CreateMap<ItemDTO, Item>();
            //CreateMap<ProjectDetailsDTO, ProjectDetails>();
            //CreateMap<ExtraDetailsDTO, ExtraDetails>();

        }
    }
}
