namespace TaskManagerAPI.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public bool Success { get; set; } = true;
        public string? Message { get; set; }
    }
}
