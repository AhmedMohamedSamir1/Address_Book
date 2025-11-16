using Address_Book.ApiHandler;
using Address_Book.Application.DTOs.AddressBook;
using Address_Book.Application.FluentValidator;
using Address_Book.Application.Models;
using Address_Book.Application.PageParams;
using Address_Book.Application.Pagination;
using Address_Book.Application.Services.AddressBookService;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Address_Book.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressBookController : ControllerBase
    {
        private readonly IAddressBookService addressBookService;
        private readonly IValidator<AddressBookDTO> addressBookValidator;
        public AddressBookController(IAddressBookService addressBookService, IValidator<AddressBookDTO> addressBookValidator)
        {
            this.addressBookService = addressBookService;
            this.addressBookValidator = addressBookValidator;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromForm]AddressBookDTO addressBookDTO)
        {
            var validationResult = await addressBookValidator.ValidateAsync(addressBookDTO);
            if (validationResult.IsValid == false)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(new ApiValidation() { Errors = errors });
            }
            OperationResult res = await addressBookService.AddWithSaveAsync(addressBookDTO);
            if (res.Success)
            {
                return Ok(new ApiResponse(StatusCodes.Status200OK, true, "address book is added successfully"));
            }
            return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, res.Success, res.ErrorMessage));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, [FromForm] AddressBookDTO addressBookDTO)
        {
            var validator = (AddressBookValidator)addressBookValidator;
            validator.SetId(id);
            var validationResult = await validator.ValidateAsync(addressBookDTO);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(new ApiValidation() { Errors = errors });
            }
            OperationResult result = await addressBookService.UpdateAsync(id, addressBookDTO);
            if (result.Success)
                return Ok(new ApiResponse(StatusCodes.Status200OK, true, "address book is updated successfully"));

            return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, result.Success, result.ErrorMessage));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            OperationResult<AddressBookGetDTO?> result = await addressBookService.GetByIdAsync(id);
            if (!result.Success)
            {
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, result.Success, result.ErrorMessage));
            }
            return Ok(new ApiResponse<AddressBookGetDTO>(StatusCodes.Status200OK, result.Data, true, "Success"));
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await addressBookService.DeleteWithSaveAsync(id);
            if (!result.Success)
            {
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, result.Success, result.ErrorMessage));
            }
            else
            {
                return Ok(new ApiResponse(StatusCodes.Status400BadRequest, result.Success, "deleting successfully"));
            }
        }

        [HttpGet("GetPagedList")]
        public async Task<IActionResult> GetPagedList([FromQuery] AddressBookParams pageParam)
        {
            var operationResult = await addressBookService.GetPagedListAsync(pageParam);
            if (!operationResult.Success)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, operationResult.Success, operationResult.ErrorMessage));

            return Ok(new ApiResponse<PaginationResult<AddressBookGetDTO>>(StatusCodes.Status200OK, operationResult.Data, operationResult.Success, "success"));
        }

        [HttpGet("ExportData")]
        public async Task<IActionResult> exportUsers()
        {
            OperationResult<string> result = await addressBookService.ExportData();
            if (result.Success)
            {
                var bytes = System.IO.File.ReadAllBytes(result.Data!);

                return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AddressesBooks.xlsx");
            }
            return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, result.Success, result.ErrorMessage));
        }

        [HttpGet("IsNameUnique")]
        public async Task<IActionResult> All(string name, int id = 0)
        {

            var operationResult = await addressBookService.IsFullNameUniqueAsync(name, id);
            if (!operationResult)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, operationResult, "full name is not unique"));

            return Ok(new ApiResponse(StatusCodes.Status200OK, operationResult, "success"));
        }


        [HttpGet("IsEmailUnique")]
        public async Task<IActionResult> IsEmailUnique(string email, int id = 0)
        {

            var operationResult = await addressBookService.IsEmailUniqueAsync(email, id);
            if (!operationResult)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, operationResult, "email is not unique"));

            return Ok(new ApiResponse(StatusCodes.Status200OK, operationResult, "success"));
        }


        [HttpGet("IsPhoneUnique")]
        public async Task<IActionResult> IsPhoneUnique(string phone, int id = 0)
        {

            var operationResult = await addressBookService.IsPhoneUniqueAsync(phone, id);
            if (!operationResult)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, operationResult, "phone is not unique"));

            return Ok(new ApiResponse(StatusCodes.Status200OK, operationResult, "success"));
        }



    }
}
