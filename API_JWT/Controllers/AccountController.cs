using API_JWT.DTOs;
using API_JWT.DTOs.Account;
using API_JWT.Extensions;
using API_JWT.Models;
using API_JWT.Services.IServices;
using APIUtitlity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace API_JWT.Controllers
{

    public class AccountController : AppCoreController
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;

        public AccountController(UserManager<AppUser> userManager,
                                 SignInManager<AppUser> signInManager,
                                 ITokenService tokenService)
        {
            _userManager=userManager;
            _signInManager=signInManager;
            _tokenService = tokenService;
        }



        [Authorize]
        [HttpGet("refresh-appuser")]
        public async Task<ActionResult<AppUserDTO>> RefreshAppUser()
        {
            var user = await _userManager.Users
                .Where(x=>x.Id==User.GetUserId())
                .FirstOrDefaultAsync();

            if (user == null) 
            {
                RemoveJwtCookie();
                return Unauthorized(new ApiResponse(401));
            }

            return CreateAppUserDTO(user);
        }
        
        
        [HttpGet("auth-status")]
        public IActionResult IsLoggedIn()
        {
            return Ok(new { IsAuthenticated = User.Identity?.IsAuthenticated ?? false });
        }

        [HttpPost("login")]
        public async Task<ActionResult<AppUserDTO>> Login (LoginDTO model)
        {
            var user=await _userManager.Users
                .Where(x=>x.UserName == model.UserName)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                user= await _userManager.Users
                    .Where(x=>x.Email==model.UserName)
                    .FirstOrDefaultAsync();
            
            }

            if (user == null) return Unauthorized(new ApiResponse(401, message:"Invalid username or password"));

            var result= await _signInManager.CheckPasswordSignInAsync(user, model.Password,true);

            if(!result.Succeeded)
            {
                RemoveJwtCookie();

                if(result.IsLockedOut)
                {
                    return Unauthorized(new ApiResponse(401, title: "Account Locked",
                                        message: SD.AccountLockedMessage(user.LockoutEnd.Value.DateTime),
                                        isHtmlEnabled: true,
                                        displayByDefault: true));
                }


                return Unauthorized(new ApiResponse(401, message: "Invalid username or password"));
            }
            
            return CreateAppUserDTO(user);

        }

        [HttpPost("register")]
        public async Task<IActionResult>Register(RegisterDTO model)
        {
            if (await CheckEmailExistsAsync(model.Email))
            {
                return BadRequest(new ApiResponse(400, message: $"An account has been register with '{model.Email}'. Please try using another email address"));
            }

            if (await CheckNameExistsAsync(model.Name))
            {
                return BadRequest(new ApiResponse(400, message: $"An account has been register with '{model.Name}'. Please try using another name"));
            }

            var userToAdd= new AppUser
            {
                Name = model.Name,
                UserName = model.Name.ToLower(),
                Email = model.Email,
                EmailConfirmed=true,
                LockoutEnabled=true,
            };

            var result=await _userManager.CreateAsync(userToAdd, model.Password);
            //if (!result.Succeeded) return BadRequest(result.Errors); //`puede dar pistas sobre fallo en el password
            if (!result.Succeeded) return BadRequest("A fail was present. Register failed");

            return Ok(new ApiResponse(200, message: "Your account has been created, you can login"));
        }


        [HttpGet("name-taken")]
        public async Task<IActionResult> NameTaken([FromQuery] string name)
        {
            return Ok(new { IsTaken = await CheckNameExistsAsync(name) });
        }

        [HttpGet("email-taken")]
        public async Task<IActionResult> EmailTaken([FromQuery] string email)
        {
            return Ok(new { IsTaken = await CheckEmailExistsAsync(email) });
        }


        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            RemoveJwtCookie();
            return NoContent();
        }

        //

        private AppUserDTO CreateAppUserDTO(AppUser user)
        {
            string jwt= _tokenService.CreateJWT(user);
            SetJWTCookie(jwt);

            return new AppUserDTO
            {
                Name = user.Name,
                JWT = jwt,
            };
        }

        private void  SetJWTCookie(string jwt)
        {
            var cookieOptions = new CookieOptions
            {
                IsEssential = true,
                HttpOnly = true,
                Secure = true,
                Expires = DateTime.UtcNow.AddDays(int.Parse(Configuration["JWT:ExpiresInDays"])),
                SameSite = SameSiteMode.None,
            };

            Response.Cookies.Append(SD.IdentityAppCookie, jwt, cookieOptions);

        }

        private void RemoveJwtCookie()
        {
            Response.Cookies.Delete(SD.IdentityAppCookie);
        }




        private async Task<bool> CheckEmailExistsAsync(string email)
        {
            return await _userManager.Users.AnyAsync(x => x.Email == email);

        }

        private async Task<bool> CheckNameExistsAsync(string name)
        {
            return await _userManager.Users.AnyAsync(x => x.UserName == name.ToLower());
        }
    }
}
