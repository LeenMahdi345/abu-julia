using Uni.Contracts.DTOs.Requests.AccountRequests;
using Uni.Contracts.DTOs.Responses;
namespace Uni.BLL.Interfaces;
public interface IAuthRepository
    {
    Task<bool> Register(RegisterRequest register);
    Task<LoginResponse> Login(LoginRequest login);
    Task Logout();
    }

