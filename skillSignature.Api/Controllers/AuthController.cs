using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using skillSignature.Application.Common;
using skillSignature.Application.DTOs.Auth;

namespace skillSignature.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;
        private readonly IValidator<SignUpRequestDto> _signUpValidator;
        private readonly IValidator<LoginRequestDto> _loginValidator;

        public AuthController(AuthService auth,
            IValidator<SignUpRequestDto> sv, IValidator<LoginRequestDto> lv)
        { _auth = auth; _signUpValidator = sv; _loginValidator = lv; }

        /// <summary>Register a new developer account</summary>
        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] SignUpRequestDto dto)
        {
            var v = await _signUpValidator.ValidateAsync(dto);
            if (!v.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Validation failed",
                    v.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })));

            var result = await _auth.SignUpAsync(dto);
            return StatusCode(201, ApiResponse<AuthResponseDto>.Ok(result, "Account created successfully."));
        }

        /// <summary>Login and receive JWT token</summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            var v = await _loginValidator.ValidateAsync(dto);
            if (!v.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Validation failed",
                    v.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })));

            var result = await _auth.LoginAsync(dto);
            return Ok(ApiResponse<AuthResponseDto>.Ok(result, "Login successful."));
        }
    }

}
