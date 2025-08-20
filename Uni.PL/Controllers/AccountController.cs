using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Uni.BLL.Interfaces;
using Uni.Contracts.DTOs.Requests.AccountRequests;
using Uni.DAL.Models;

namespace Uni.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAuthRepository authRepository;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IEmailSender email;
        public AccountController(IAuthRepository authRepository, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailSender email)

        {
            this.authRepository = authRepository;
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.email = email;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest register, [FromServices] IValidator<RegisterRequest> validator)
        {
            var validationResult = await validator.ValidateAsync(register);

            if (!validationResult.IsValid)
            {
                var modelState = new ModelStateDictionary();

                validationResult.Errors.ForEach(error =>
                {
                    modelState.AddModelError(error.PropertyName, error.ErrorMessage);
                });

                return ValidationProblem(modelState);
            }

            var result = await authRepository.Register(register);

            if (result)
            {


                await email.SendEmailAsync(
                    register.Email,
                    "Welcome To UniSwap",
                    "UniSwap is ready for you—discover projects, swap skills, and grow together"
                );

                return Ok("Registered successfully.");
            }

            return BadRequest("Registration failed.");
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
            {
                return Unauthorized("Email or password incorrect");
            }

            var user = await authRepository.Login(model);

            if (user.user == null)
            {
                return BadRequest("Please try to enter the email and password correctly");
            }

            return Ok(user);
        }



    }
}
