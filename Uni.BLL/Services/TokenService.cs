using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Uni.BLL.Interfaces.IServices;
using Uni.DAL.Models;

namespace Uni.BLL.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration configuration;
        private readonly string secretKey;
        private readonly UserManager<ApplicationUser> userManager;

        public TokenService(IConfiguration configuration, UserManager<ApplicationUser> userManager)
        {
            this.configuration = configuration;

            secretKey = configuration.GetSection("Apisettings")["secret"];
            this.userManager = userManager;
        }
        public async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            var key = Encoding.ASCII.GetBytes(secretKey);
            var roles = await userManager.GetRolesAsync(user);

            var claims = new List<Claim>
{
              new Claim(ClaimTypes.Name , user.UserName)

};

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(5),
                SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                 SecurityAlgorithms.HmacSha256Signature)
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);






        }
    }
}
