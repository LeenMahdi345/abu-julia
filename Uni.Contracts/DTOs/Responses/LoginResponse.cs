using Uni.DAL.Models;

namespace Uni.Contracts.DTOs.Responses
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public ApplicationUser user { get; set; }

        public string Role { get; set; }


    }

}
