using Microsoft.AspNetCore.Identity;
using Uni.BLL.Interfaces;
using Uni.BLL.Interfaces.IServices;
using Uni.Contracts.DTOs.Requests.AccountRequests;
using Uni.Contracts.DTOs.Responses;
using Uni.DAL.Data;
using Uni.DAL.Models;

namespace Uni.BLL.Repository;
public class AuthRepository : IAuthRepository
{
    private ApplicationDbContext dbContext;
    private readonly UserManager<ApplicationUser> userManager;
    private readonly SignInManager<ApplicationUser> signInManager;
    private readonly ITokenService tokenService;

    public AuthRepository(ApplicationDbContext dbContext, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> SignInManager, ITokenService tokenService)
    {
        this.dbContext = dbContext;
        this.userManager = userManager;
        signInManager = SignInManager;
        this.tokenService = tokenService;

    }
    public async Task<bool> Register(RegisterRequest register)
    {
        var user = new ApplicationUser
        {
            UserName = register.UserName,
            Email = register.Email,
            UniversityMajor = register.UniversityMajor,
            AcademicYear = register.AcademicYear
        };
        var result = await userManager.CreateAsync(user, register.Password);

        if (result.Succeeded)
        {
            if (register.Skills != null && register.Skills.Any())
            {
                var userSkills = register.Skills.Select(skill => new UserSkill
                {
                    UserId = user.Id,
                    SkillName = skill
                }).ToList();

                dbContext.UserSkills.AddRange(userSkills);
                await dbContext.SaveChangesAsync();
            }
            return true;
        }

        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
        Console.WriteLine(errors);

        return false;
    }


    public async Task<LoginResponse> Login(LoginRequest login)
    {
        var user = await userManager.FindByEmailAsync(login.Email);
        if (user == null)
        {
            return new LoginResponse()
            {
                user = null,
                Token = " "
            };
        }
        var checkPassword = await signInManager.CheckPasswordSignInAsync(user, login.Password, false);
        if (!checkPassword.Succeeded)
        {
            return new LoginResponse()
            {
                user = null,
                Token = " "
            };
        }
        var role = await userManager.GetRolesAsync(user);

        return new LoginResponse()
        {
            user = user,
            Token = await tokenService.CreateTokenAsync(user),
            Role = role.FirstOrDefault(),
        };
    }

    public Task<IdentityResult> ChangePassword(ApplicationUser userInfo, ChangePasswordRequest changePassword)
    {
        throw new NotImplementedException();
    }


    public Task Logout()
    {
        throw new NotImplementedException();

    }


}

