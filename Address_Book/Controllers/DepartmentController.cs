using Address_Book.ApiHandler;
using Address_Book.Application.DTOs.Department;
using Address_Book.Application.DTOs.Job;
using Address_Book.Application.FluentValidator;
using Address_Book.Application.Models;
using Address_Book.Application.Pagination;
using Address_Book.Application.Services.DepartmentService;
using Address_Book.Application.Services.JobService;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Address_Book.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService departmentService;
        private readonly IValidator<DepartmentDTO> departmentValidator;
        public DepartmentController(IDepartmentService departmentService, IValidator<DepartmentDTO> departmentValidator)
        {
            this.departmentService = departmentService;
            this.departmentValidator = departmentValidator;
        }

        [HttpPost]
        public async Task<IActionResult> Add(DepartmentDTO departmentDTO)
        {
            var validationResult = await departmentValidator.ValidateAsync(departmentDTO);
            if (validationResult.IsValid == false)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(new ApiValidation() { Errors = errors });
            }
            OperationResult res = await departmentService.AddWithSaveAsync(departmentDTO);
            if (res.Success)
            {
                return Ok(new ApiResponse(StatusCodes.Status200OK, true, "department is added successfully"));
            }
            return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, res.Success, res.ErrorMessage));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, DepartmentDTO DepartmentDTO)
        {
            var validator = (DepartmentValidator)departmentValidator;
            validator.SetId(id);
            var validationResult = await validator.ValidateAsync(DepartmentDTO);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(new ApiValidation() { Errors = errors });
            }
            OperationResult result = await departmentService.UpdateAsync(id, DepartmentDTO);
            if (result.Success)
                return Ok(new ApiResponse(StatusCodes.Status200OK, true, "department is updated successfully"));

            return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, result.Success, result.ErrorMessage));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            OperationResult<DepartmentGetDTO?> result = await departmentService.GetByIdAsync(id);
            if (!result.Success)
            {
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, result.Success, result.ErrorMessage));
            }
            return Ok(new ApiResponse<DepartmentGetDTO>(StatusCodes.Status200OK, result.Data, true, "Success"));
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await departmentService.DeleteWithSaveAsync(id);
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
        public async Task<IActionResult> GetPagedList([FromQuery] PageParam pageParam)
        {
            var operationResult = await departmentService.GetPagedListAsync(pageParam);
            if (!operationResult.Success)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, operationResult.Success, operationResult.ErrorMessage));

            return Ok(new ApiResponse<PaginationResult<DepartmentGetDTO>>(StatusCodes.Status200OK, operationResult.Data, operationResult.Success, "success"));
        }


        [HttpGet("All")]
        public async Task<IActionResult> All()
        {

            var operationResult = await departmentService.GetAllAsync();
            if (!operationResult.Success)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, operationResult.Success, operationResult.ErrorMessage));

            return Ok(new ApiResponse<List<DepartmentGetDTO>>(StatusCodes.Status200OK, operationResult.Data, operationResult.Success, "success"));
        }


        [HttpGet("IsNameUnique")]
        public async Task<IActionResult> All(string name, int id = 0)
        {

            var operationResult = await departmentService.IsNameUniqueAsync(name, id);
            if (!operationResult)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, operationResult, "name is not unique"));

            return Ok(new ApiResponse(StatusCodes.Status200OK, operationResult, "success"));
        }

    }
}
