using System.ComponentModel.DataAnnotations;

namespace Uni.Contracts.DTOs.Requests.AccountRequests
    {
    public class ChangePasswordRequest
        {
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }

        [Compare(nameof(NewPassword), ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        }
    }
