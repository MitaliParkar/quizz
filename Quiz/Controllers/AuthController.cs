
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Quiz.Models;
using System.Security.Claims;

namespace Quiz.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AuthController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        
        //[HttpPost("login")]
        //[AllowAnonymous]
        //public async Task<IActionResult> Login(LoginDto dto)
        //{
        //    var user = await _userManager.FindByEmailAsync(dto.Email);

        //    if (user == null)
        //        return Unauthorized();

        //    var result = await _signInManager.PasswordSignInAsync(
        //        user,
        //        dto.Password,
        //        true,
        //        false);

        //    if (!result.Succeeded)
        //        return Unauthorized();

        //    // ✅ RETURN USERNAME + EMAIL
        //    return Ok(new
        //    {
        //        username = user.UserName,
        //        email = user.Email
        //    });
        //}
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
                return Unauthorized();

            var result = await _signInManager.PasswordSignInAsync(
                user,
                dto.Password,
                true,
                false);

            if (!result.Succeeded)
                return Unauthorized();

            // ✅ ✅ IMPORTANT FIX
            return Ok(new
            {
                username = user.UserName,
                email = user.Email
            });
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = new AppUser
            {
                Email = dto.Email,
                UserName = dto.Email.Split('@')[0] 
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager.AddToRoleAsync(user, "User");

            return Ok(new
            {
                username = user.UserName,
                email = user.Email
            });
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
                return NotFound();

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            HttpContext.Session.SetString("ResetEmail", user.Email);
            HttpContext.Session.SetString("ResetToken", token);

            return Ok();
        }

        [HttpPost("change-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var email = HttpContext.Session.GetString("ResetEmail");
            var token = HttpContext.Session.GetString("ResetToken");

            if (email == null || token == null)
                return Unauthorized();

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                return Unauthorized();

            var result = await _userManager.ResetPasswordAsync(
                user,
                token,
                dto.NewPassword);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            HttpContext.Session.Clear();

            return Ok();
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Ok();
        }
        [HttpPost("update-profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            user.UserName = dto.Name;   

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new
            {
                username = user.UserName,
                email = user.Email
            });
        }

        public record UpdateProfileDto(string Name);
    }
}