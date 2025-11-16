using Address_Book.Application.DTOs.AppUser;
using Address_Book.Domain.Models.Entities;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Address_Book.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly UserManager<ApplicationUser> userManager;

        public UserController(UserManager<ApplicationUser> userManager) {
            this.userManager = userManager;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterUser()
        {
            try
            {
                string email = "address.book@gmail.com";
                string pass = "Asd_123456";
                ApplicationUser appUser = new()
                {
                    Email = email,
                    UserName = email,
                    PasswordHash = "Asd_123456",
                };

                var res=  await userManager.FindByEmailAsync(appUser.Email);
                if (res != null)
                {
                    return Ok(new ApiHandler.ApiResponse<LoginDTO>(StatusCodes.Status200OK, new LoginDTO() { Email = email, Password = "Asd_123456" }, true, "success"));

                }

                IdentityResult result = await userManager.CreateAsync(appUser, "Asd_123456"); // create user
                if (result.Succeeded == false)
                {
                    return BadRequest(new ApiHandler.ApiResponse(StatusCodes.Status400BadRequest, false, "failed"));

                }
                return Ok(new ApiHandler.ApiResponse<LoginDTO>(StatusCodes.Status200OK, new LoginDTO() { Email = email, Password = "Asd_123456" }, true, "success"));

            }
            catch
            {
                return BadRequest(new ApiHandler.ApiResponse(StatusCodes.Status400BadRequest, false, "failed"));
            }
        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            var appUser = await userManager.FindByEmailAsync(loginDTO.Email);

            if (appUser == null)
            {
                return BadRequest(new ApiHandler.ApiResponse(StatusCodes.Status400BadRequest, false, "wrong email or password"));
            }

            var res = await userManager.CheckPasswordAsync(appUser, loginDTO.Password);
            if (!res)
                return BadRequest(new ApiHandler.ApiResponse(StatusCodes.Status400BadRequest, false, "wrong email or password"));

            return Ok(new ApiHandler.ApiResponse<LoginDTO>(StatusCodes.Status200OK, new LoginDTO() { Email = appUser.Email, Password = "Asd_123456" }, true, "success"));
        }
    }
}
