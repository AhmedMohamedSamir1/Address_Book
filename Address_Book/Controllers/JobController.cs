using Address_Book.ApiHandler;
using Address_Book.Application.DTOs.Job;
using Address_Book.Application.FluentValidator;
using Address_Book.Application.Models;
using Address_Book.Application.Pagination;
using Address_Book.Application.Services.JobService;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Address_Book.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        private readonly IJobService jobService;
        private readonly IValidator<JobDTO> jobValidator;
        public JobController(IJobService jobService, IValidator<JobDTO> jobValidator)
        {
            this.jobService = jobService;
            this.jobValidator = jobValidator;
        }

        [HttpPost]
        public async Task<IActionResult> Add(JobDTO JobDTO)
        {
            var validationResult = await jobValidator.ValidateAsync(JobDTO);
            if (validationResult.IsValid == false)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(new ApiValidation() { Errors = errors });
            }
            OperationResult res = await jobService.AddWithSaveAsync(JobDTO);
            if (res.Success)
            {
                return Ok(new ApiResponse(StatusCodes.Status200OK, true, "job is added successfully"));
            }
            return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, res.Success, res.ErrorMessage));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, JobDTO JobDTO)
        {
            var validator = (JobValidator)jobValidator;
            validator.SetId(id);
            var validationResult = await validator.ValidateAsync(JobDTO);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(new ApiValidation() { Errors = errors });
            }
            OperationResult result = await jobService.UpdateAsync(id, JobDTO);
            if (result.Success)
                return Ok(new ApiResponse(StatusCodes.Status200OK, true, "job is updated successfully"));

            return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, result.Success, result.ErrorMessage));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            OperationResult<JobGetDTO?> result = await jobService.GetByIdAsync(id);
            if (!result.Success)
            {
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, result.Success, result.ErrorMessage));
            }
            return Ok(new ApiResponse<JobGetDTO>(StatusCodes.Status200OK, result.Data, true, "Success"));
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await jobService.DeleteWithSaveAsync(id);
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

            var operationResult = await jobService.GetPagedListAsync(pageParam);
            if (!operationResult.Success)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, operationResult.Success, operationResult.ErrorMessage));

            return Ok(new ApiResponse<PaginationResult<JobGetDTO>>(StatusCodes.Status200OK, operationResult.Data, operationResult.Success, "success"));
        }


        [HttpGet("All")]
        public async Task<IActionResult> All()
        {

            var operationResult = await jobService.GetAllAsync();
            if (!operationResult.Success)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, operationResult.Success, operationResult.ErrorMessage));

            return Ok(new ApiResponse<List<JobGetDTO>>(StatusCodes.Status200OK, operationResult.Data, operationResult.Success, "success"));
        }


        [HttpGet("IsNameUnique")]
        public async Task<IActionResult> All(string name, int id=0)
        {

            var operationResult = await jobService.IsNameUniqueAsync(name,id);
            if (!operationResult)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, operationResult, "name is not unique"));

            return Ok(new ApiResponse(StatusCodes.Status200OK, operationResult, "success"));
        }


    }
}
