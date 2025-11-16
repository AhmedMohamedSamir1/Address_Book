using Address_Book.Application.DTOs.AddressBook;
using Address_Book.Application.Models;
using Address_Book.Application.PageParams;
using Address_Book.Application.Pagination;
using Address_Book.Application.Services.GenericService;
using Address_Book.Application.Services.MediaService;
using Address_Book.Domain.Common;
using Address_Book.Domain.Interfaces;
using Address_Book.Domain.Models.Entities;
using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Hosting;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq.Expressions;
using System.Text;

namespace Address_Book.Application.Services.AddressBookService
{
    public class AddressBookService : GenericService<AddressBook, int, AddressBookDTO, AddressBookGetDTO>, IAddressBookService
    {
        private readonly IMediaService mediaService;
        private readonly IWebHostEnvironment WebHostEnvironment;
        public AddressBookService(IGenericRepository<AddressBook, int> genericRepository, IMapper mapper, IMediaService mediaService, IWebHostEnvironment webHostEnvironment) : base(genericRepository, mapper)
        {
            this.mediaService = mediaService;
            this.WebHostEnvironment = webHostEnvironment;
        }


        public override async Task<OperationResult> AddWithSaveAsync(AddressBookDTO DTO)
        {
            string? uploadedPublicId = null;
            try
            {
                AddressBook addressBook = this.mapper.Map<AddressBook>(DTO);
                await this.genericRepository.AddAsync(addressBook);

                OperationResult<UploadImgResult> operationResult = await mediaService.UploadImageAsync(DTO.Image);
                if (!operationResult.Success || operationResult.Data == null)
                {
                    return OperationResult.Fail($"{operationResult.ErrorMessage}");
                }

                uploadedPublicId = operationResult.Data.ImgPublicId;
                addressBook.ImagePath = operationResult.Data.ImgUrl;
                addressBook.ImagePublicId = operationResult.Data.ImgPublicId;
                await genericRepository.SaveAsync();
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {

                if (uploadedPublicId != null)
                    await mediaService.DeleteImageAsync(uploadedPublicId);
                return OperationResult.Fail($"{ex.Message}");
            }
        }


        public override async Task<OperationResult> DeleteWithSaveAsync(int id)
        {
            try
            {
                var entity = await genericRepository.GetByIdAsync(id);
                if (entity == null)
                    return OperationResult.Fail("Entity not found");


                OperationResult operationResult = await mediaService.DeleteImageAsync(entity.ImagePublicId);
                if (!operationResult.Success)
                    return operationResult;

                await genericRepository.DeleteWithSaveAsync(entity);

                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Failed operation: {ex.Message}");
            }
        }

        public override async Task<OperationResult> UpdateAsync(int id, AddressBookDTO DTO)
        {
            string? uploadedPublicId = null;
            string? oldPublicId = null;

            try
            {
                var existingProduct = await genericRepository.GetByIdAsync(id);
                if (existingProduct == null)
                    return OperationResult.Fail("Product not found");

                oldPublicId = existingProduct.ImagePublicId;

                mapper.Map(DTO, existingProduct);

                if (DTO.Image != null)
                {
                    var uploadResult = await mediaService.UploadImageAsync(DTO.Image);
                    if (!uploadResult.Success || uploadResult.Data == null)
                        return OperationResult.Fail(uploadResult.ErrorMessage ?? "Image upload failed");

                    uploadedPublicId = uploadResult.Data.ImgPublicId;

                    existingProduct.ImagePath = uploadResult.Data.ImgUrl;
                    existingProduct.ImagePublicId = uploadResult.Data.ImgPublicId;
                }


                if (DTO.Image != null && !string.IsNullOrEmpty(oldPublicId))
                {
                    var res = await mediaService.DeleteImageAsync(oldPublicId);
                    if (!res.Success)
                        return res;
                }

                await genericRepository.SaveAsync();
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                if (uploadedPublicId != null)
                    await mediaService.DeleteImageAsync(uploadedPublicId);

                return OperationResult.Fail($"Failed operation: {ex.Message}");
            }
        }

        public override async Task<OperationResult<AddressBookGetDTO?>> GetByIdAsync(int id)
        {
            try
            {
                var entity = await genericRepository.GetByIdAndIncludeAsync(id, "Job", "Department");
                if (entity == null)
                    return OperationResult<AddressBookGetDTO?>.Fail("Entity not found");

                return OperationResult<AddressBookGetDTO?>.Ok(mapper.Map<AddressBookGetDTO>(entity));
            }
            catch (Exception ex)
            {
                return OperationResult<AddressBookGetDTO?>.Fail($"failed operation: {ex.Message}");
            }
        }

        public override BaseResourceParameters<AddressBook> CreatePaginationParams(IPageParam? pageParam)
        {
            var addressBookParam = pageParam as AddressBookParams;
            return new BaseResourceParameters<AddressBook>()
            {
                PageNumber = pageParam!.PageNumber == null || pageParam.PageNumber <= 0 ? 1 : pageParam!.PageNumber,
                Includes = ["Job", "Department"],
                Filter = PagedListFilter(addressBookParam!)
            };
        }

        private Expression<Func<AddressBook, bool>> PagedListFilter(AddressBookParams pageParam)
        {
            var predicate = PredicateBuilder.New<AddressBook>(true);
            if (pageParam.From.HasValue)
            {
                predicate = predicate.And(AB => AB.DateOfBirth >= pageParam.From);
            }
            if (pageParam.To.HasValue)
            {
                predicate = predicate.And(AB=> AB.DateOfBirth<=pageParam.To);
            }
            if (!string.IsNullOrEmpty(pageParam.SearchText))
            {
                switch (pageParam.AddressBookSearchType)
                {
                    case (AddressBookSearchType.FullName):
                        predicate = predicate.And(A => A.FullName.ToLower().Contains(pageParam.SearchText.ToLower()));
                        break;

                    case (AddressBookSearchType.JobTitle):
                        predicate = predicate.And(A => A.Job.Name.ToLower().Contains(pageParam.SearchText.ToLower()));
                        break;

                    case (AddressBookSearchType.Department):
                        predicate = predicate.And(A => A.Department.Name.ToLower().Contains(pageParam.SearchText.ToLower()));
                        break;

                    case (AddressBookSearchType.MobileNumber):
                        predicate = predicate.And(A => A.MobileNumber.ToLower().Contains(pageParam.SearchText.ToLower()));
                        break;

                    case (AddressBookSearchType.Address):
                        predicate = predicate.And(A => A.Address.ToLower().Contains(pageParam.SearchText.ToLower()));
                        break;
                    case (AddressBookSearchType.Email):
                        predicate = predicate.And(A => A.Email.ToLower().Contains(pageParam.SearchText.ToLower()));
                        break;

                    case (AddressBookSearchType.age):
                        predicate = predicate.And(A => A.Age.ToString() == pageParam.SearchText);
                        break;

                }
            }
        
            return predicate;
        }


        public async Task<OperationResult<string>> ExportData()
        {
            try
            {

                var DbAddressesBooks = await this.genericRepository.ListAllAsync("Job", "Department");
                var AddressesBooks = mapper.Map<List<AddressBookGetDTO>>(DbAddressesBooks);


                var _root = WebHostEnvironment.ContentRootPath;
                var excelFilePath = Path.Combine(_root, "Address_Book.xlsx");
                if (File.Exists(excelFilePath))
                {
                    File.Delete(excelFilePath);
                }

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using var package = new ExcelPackage(new FileInfo(excelFilePath));

                // Create worksheet
                var worksheet = package.Workbook.Worksheets.Add("Addresses_Books"); // create file

                List<string> headerRow = new() { "Full Name", "Job Title", "Department", "Mobile", "Date of birth", "Address", "Email", "Photo", "age" };

                for (int col = 0; col < headerRow.Count; col++)
                {
                    worksheet.Cells[1, col + 1].Value = headerRow[col];

                    // Make header bold and apply background color
                    worksheet.Cells[1, col + 1].Style.Font.Bold = true;
                    worksheet.Cells[1, col + 1].Style.Font.Size = 16;
                    worksheet.Cells[1, col + 1].Style.Font.Color.SetColor(Color.White);
                    worksheet.Cells[1, col + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    worksheet.Cells[1, col + 1].Style.Fill.BackgroundColor.SetColor(Color.DarkGreen);
                    worksheet.Cells[1, col + 1].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin, Color.Black);

                }

                for (int row = 0; row < AddressesBooks.Count; row++)
                {
                    var addressBook = AddressesBooks[row];
                    worksheet.Cells[row+2, 1].Value = addressBook.FullName;
                    worksheet.Cells[row+2, 2].Value = addressBook.JobName;
                    worksheet.Cells[row+2, 3].Value = addressBook.DepartmentName;
                    worksheet.Cells[row+2, 4].Value = addressBook.MobileNumber;
                    worksheet.Cells[row+2, 5].Value = addressBook.DateOfBirth;
                    worksheet.Cells[row+2, 6].Value = addressBook.Address;
                    worksheet.Cells[row+2, 7].Value = addressBook.Email;
                    worksheet.Cells[row+2, 8].Value = addressBook.ImagePath;
                    worksheet.Cells[row+2, 9].Value = addressBook.Age;
                }

                for (int row = 0; row < AddressesBooks.Count; row++)
                {
                    for (int col = 0; col < headerRow.Count; col++)
                    {
                        if (row % 2 == 0)
                        {
                            worksheet.Cells[row + 2, col + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            worksheet.Cells[row + 2, col + 1].Style.Fill.BackgroundColor.SetColor(Color.White);
                        }
                        else
                        {
                            worksheet.Cells[row + 2, col + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            worksheet.Cells[row + 2, col + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                        }
                        // Add borders for each cell
                        worksheet.Cells[row + 2, col + 1].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin, Color.Black);
                    }
                }
                    // Apply alternating row colors (white/gray)
                
               
                package.Save();
                return OperationResult<string>.Ok(excelFilePath);
            }
            catch
            {
                return OperationResult<string>.Fail("operation failed");
            }

        }

        public async Task<bool> IsFullNameUniqueAsync(string name, int id = 0)
        {
            try
            {
                if (id==0)
                {
                    var count = await genericRepository.GetCountWithFilterAsync(e => e.FullName.ToLower() == name.ToLower());
                    return count == 0;
                }
                else
                {
                    var count = await genericRepository.GetCountWithFilterAsync(e => e.FullName.ToLower() == name.ToLower() && !e.Id!.Equals(id));
                    return count == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> IsEmailUniqueAsync(string email, int id = 0)
        {
            try
            {
                if (id == 0)
                {
                    var count = await genericRepository.GetCountWithFilterAsync(e => e.Email.ToLower() == email.ToLower());
                    return count == 0;
                }
                else
                {
                    var count = await genericRepository.GetCountWithFilterAsync(e => e.Email.ToLower() == email.ToLower() && !e.Id!.Equals(id));
                    return count == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> IsPhoneUniqueAsync(string phone, int id = 0)
        {
            try
            {
                if (id == 0)
                {
                    var count = await genericRepository.GetCountWithFilterAsync(e => e.MobileNumber.ToLower() == phone.ToLower());
                    return count == 0;
                }
                else
                {
                    var count = await genericRepository.GetCountWithFilterAsync(e => e.MobileNumber.ToLower() == phone.ToLower() && !e.Id!.Equals(id));
                    return count == 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
