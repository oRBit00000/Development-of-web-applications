namespace WebAPI.DTOs
{
    public class ChangePasswordDto
    {
        public string Username { get; set; } = null!;
        public string CurrentPassword { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }
} 