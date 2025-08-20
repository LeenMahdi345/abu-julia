namespace Uni.Contracts.DTOs.Requests.AccountRequests
    {
    public class RegisterRequest
        {
        public string UserName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;

        public string ConfirmPassword { get; set; } = null!;

        public List<string> Skills { get; set; } = new List<string>();
        public string UniversityMajor { get; set; }

        public string? AcademicYear { get; set; }
        }
    }
