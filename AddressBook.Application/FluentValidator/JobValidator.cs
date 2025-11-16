using Address_Book.Application.DTOs.Job;
using Address_Book.Application.Services.JobService;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Address_Book.Application.FluentValidator
{
    public class JobValidator: AbstractValidator<JobDTO>
    {
        public int Id;
        private readonly IJobService jobService;
        public JobValidator(IJobService jobService) 
        {
        
            this.jobService = jobService;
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
            return jobService.IsNameUniqueAsync(name, id);
        }
    }
}
