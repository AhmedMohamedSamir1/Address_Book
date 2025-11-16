using Address_Book.Application.DTOs.Department;
using Address_Book.Application.Services.DepartmentService;
using Address_Book.Application.Services.JobService;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Address_Book.Application.FluentValidator
{
    public class DepartmentValidator: AbstractValidator<DepartmentDTO>
    {
        public int Id;
        private readonly IDepartmentService departmentService;
        public DepartmentValidator(IDepartmentService departmentService)
        {

            this.departmentService = departmentService;
            RuleFor(s => s.Name)
                .NotEmpty().WithMessage("name is required").DependentRules(() =>
                {
                    RuleFor(x => x.Name).MustAsync((name, token) => this.IsNameUnique(name, Id)).WithMessage("name must be unique");
                });
        }

        public void SetId(int id)
        {
            this.Id = id;
        }

        public Task<bool> IsNameUnique(string name, int id)
        {
            return departmentService.IsNameUniqueAsync(name, id);
        }
    }
}
