using Address_Book.Application.DTOs.AddressBook;
using Address_Book.Domain.Interfaces;
using Address_Book.Domain.Models.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Address_Book.Application.FluentValidator
{
    public class AddressBookValidator : AbstractValidator<AddressBookDTO>
    {
        private readonly IGenericRepository<AddressBook, int> addressBookRepo;
        private readonly IGenericRepository<Job, int> jobRepo;
        private readonly IGenericRepository<Department, int> departmentRepo;

        int Id;
        public AddressBookValidator(IGenericRepository<AddressBook, int> addressBookRepo, IGenericRepository<Job, int> jobRepo,
            IGenericRepository<Department, int> departmentRepo)
        {
            this.addressBookRepo = addressBookRepo;
            this.jobRepo = jobRepo;
            this.departmentRepo = departmentRepo;


            RuleFor(s => s.FullName)
                .NotEmpty().WithMessage("full name is required").DependentRules(() =>
                {
                    RuleFor(x => x.FullName).MustAsync((fullName, token) => this.IsFullNameUnique(fullName, Id)).WithMessage("full name must be unique");
                });

            RuleFor(s => s.JobId)
                .NotEmpty().WithMessage("job id is required").DependentRules(() =>
                {
                    RuleFor(x => x.JobId).MustAsync((jobId, token) => this.IsJobExsit(jobId)).WithMessage($"job id is not exsit");
                });

            RuleFor(s => s.DepartmentId)
            .NotEmpty().WithMessage("department id is required").DependentRules(() =>
            {
                RuleFor(x => x.DepartmentId).MustAsync((departmentId, token) => this.IsDepartmentExsit(departmentId)).WithMessage($"department id is not exsit");
            });

            RuleFor(s => s.MobileNumber)
               .NotEmpty().WithMessage("mobile number is required")
               .Matches(@"^[0](10|11|12|15)[0-9]{8}$").WithMessage("Invalid phone number format")
               .DependentRules(() =>
               {
                   RuleFor(x => x.MobileNumber).MustAsync((mobileNum, token) => this.IsPhoneNumberUnique(mobileNum, Id)).WithMessage($"mobile number must be unique");
               });


            RuleFor(s => s.Email)
               .NotEmpty().WithMessage("email is required")
               .EmailAddress().WithMessage("email need to be valid")
               . DependentRules(() =>
               {
                   RuleFor(x => x.Email).MustAsync((email, token) => this.IsEmailUnique(email, Id)).WithMessage($"email must be unique");
               });


            RuleFor(s => s.DateOfBirth).NotEmpty().WithMessage("DateOfBirth is required");

            RuleFor(s => s.Address).NotEmpty().WithMessage("address is required");

            RuleFor(s => s.Age).NotEmpty().WithMessage("age is required");


            //When adding
            When(x => Id == 0, () =>
            {
                RuleFor(p => p.Image).NotEmpty().WithMessage("image is required").DependentRules(() =>
                {
                    RuleFor(x => x.Image).Must((img) => isImgValid(img)).WithMessage("only image files are allowed (jpg, jpeg, png, gif, bmp, webp)");
                });
            });


            // when edit
            When(x => Id != 0, () =>
            {
                RuleFor(x => x.Image)
                .Must(isImgValid)
                .WithMessage("only image files are allowed (jpg, jpeg, png, gif, bmp, webp)")
                .When(x => x.Image != null);

            });


        }


        public void SetId(int id)
        {
            this.Id = id;
        }


        public bool isImgValid(IFormFile file)
        {
            if (file == null)
            {
                return false;
            }

            var permittedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLower();

            return file.ContentType.StartsWith("image/") && permittedExtensions.Contains(extension);
        }

        public async Task<bool> IsPhoneNumberUnique(string phone, int id)
        {
            try
            {
                if (id==0)
                {
                    var count = await addressBookRepo.GetCountWithFilterAsync(e => e.MobileNumber.ToLower() == phone.ToLower());
                    return count == 0;
                }
                else
                {
                    var count = await addressBookRepo.GetCountWithFilterAsync(e => e.MobileNumber.ToLower() == phone.ToLower() && !e.Id!.Equals(id));
                    return count == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> IsFullNameUnique(string fullName, int id)
        {
            try
            {
                if (id == 0)
                {
                    var count = await addressBookRepo.GetCountWithFilterAsync(e => e.FullName.ToLower() == fullName.ToLower());
                    return count == 0;
                }
                else
                {
                    var count = await addressBookRepo.GetCountWithFilterAsync(e => e.FullName.ToLower() == fullName.ToLower() && !e.Id!.Equals(id));
                    return count == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> IsEmailUnique(string email, int id)
        {
            try
            {
                if (id == 0)
                {
                    var count = await addressBookRepo.GetCountWithFilterAsync(e => e.Email.ToLower() == email.ToLower());
                    return count == 0;
                }
                else
                {
                    var count = await addressBookRepo.GetCountWithFilterAsync(e => e.Email.ToLower() == email.ToLower() && !e.Id!.Equals(id));
                    return count == 0;
                }
            }
            catch
            {
                return false;
            }
        }


        public  async Task<bool> IsDepartmentExsit(int id)
        {
            return await departmentRepo.Exists(d => d.Id == id);
        }

        public async Task<bool> IsJobExsit(int id)
        {
            return await jobRepo.Exists(J => J.Id == id);
        }

    }
}
