
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Quiz.Models;
//using System.Security.Claims;

//namespace Quiz.Controllers
//{
//    [ApiController]
//    [Route("api/auth")]
//    public class AuthController : ControllerBase
//    {
//        private readonly UserManager<AppUser> _userManager;
//        private readonly SignInManager<AppUser> _signInManager;

//        public AuthController(
//            UserManager<AppUser> userManager,
//            SignInManager<AppUser> signInManager)
//        {
//            _userManager = userManager;
//            _signInManager = signInManager;
//        }



//        [HttpPost("login")]
//        [AllowAnonymous]
//        public async Task<IActionResult> Login(LoginDto dto)
//        {
//            var user = await _userManager.FindByEmailAsync(dto.Email);

//            if (user == null)
//                return Unauthorized();

//            var result = await _signInManager.PasswordSignInAsync(
//                user,
//                dto.Password,
//                true,
//                false);

//            if (!result.Succeeded)
//                return Unauthorized();

//            // ✅ ✅ IMPORTANT FIX
//            return Ok(new
//            {
//                username = user.UserName,
//                email = user.Email
//            });
//        }

//        [HttpPost("register")]
//        [AllowAnonymous]
//        public async Task<IActionResult> Register(RegisterDto dto)
//        {
//            var user = new AppUser
//            {
//                Email = dto.Email,
//                UserName = dto.Email.Split('@')[0] 
//            };

//            var result = await _userManager.CreateAsync(user, dto.Password);

//            if (!result.Succeeded)
//                return BadRequest(result.Errors);

//            await _userManager.AddToRoleAsync(user, "User");

//            return Ok(new
//            {
//                username = user.UserName,
//                email = user.Email
//            });
//        }

//        [HttpPost("forgot-password")]
//        [AllowAnonymous]
//        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
//        {
//            var user = await _userManager.FindByEmailAsync(dto.Email);

//            if (user == null)
//                return NotFound();

//            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

//            HttpContext.Session.SetString("ResetEmail", user.Email);
//            HttpContext.Session.SetString("ResetToken", token);

//            return Ok();
//        }

//        [HttpPost("change-password")]
//        [AllowAnonymous]
//        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
//        {
//            var email = HttpContext.Session.GetString("ResetEmail");
//            var token = HttpContext.Session.GetString("ResetToken");

//            if (email == null || token == null)
//                return Unauthorized();

//            var user = await _userManager.FindByEmailAsync(email);

//            if (user == null)
//                return Unauthorized();

//            var result = await _userManager.ResetPasswordAsync(
//                user,
//                token,
//                dto.NewPassword);

//            if (!result.Succeeded)
//                return BadRequest(result.Errors);

//            HttpContext.Session.Clear();

//            return Ok();
//        }

//        [HttpPost("logout")]
//        [Authorize]
//        public async Task<IActionResult> Logout()
//        {
//            await _signInManager.SignOutAsync();
//            return Ok();
//        }
//        [HttpPost("update-profile")]
//        [Authorize]
//        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
//        {
//            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

//            var user = await _userManager.FindByIdAsync(userId);

//            if (user == null)
//                return NotFound();

//            user.UserName = dto.Name;   

//            var result = await _userManager.UpdateAsync(user);

//            if (!result.Succeeded)
//                return BadRequest(result.Errors);

//            return Ok(new
//            {
//                username = user.UserName,
//                email = user.Email
//            });
//        }

//        public record UpdateProfileDto(string Name);
//    }
//}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Quiz.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Quiz.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _config;

        public AuthController(
            UserManager<AppUser> userManager,
            IConfiguration config)
        {
            _userManager = userManager;
            _config = config;
        }

        // ✅ JWT LOGIN
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
                return Unauthorized("Invalid email");

            var isValid = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (!isValid)
                return Unauthorized("Invalid password");

            //var claims = new[]
            //{
            //    new Claim(ClaimTypes.NameIdentifier, user.Id),
            //    new Claim(ClaimTypes.Email, user.Email),
            //    new Claim(ClaimTypes.Name, user.UserName)
            //};
            // ✅ GET USER ROLES
            var roles = await _userManager.GetRolesAsync(user);

            // ✅ CREATE CLAIMS
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.UserName)
            };

            // ✅ ADD ROLE CLAIMS (VERY IMPORTANT)
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                username = user.UserName,
                email = user.Email
            });
        }

        // ✅ REGISTER (no change needed)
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

        // ✅ FORGOT PASSWORD (can keep session)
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

        // ✅ CHANGE PASSWORD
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

        // ✅ REMOVE LOGOUT (JWT does not need server logout)

        // ✅ UPDATE PROFILE (NO CHANGE)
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
