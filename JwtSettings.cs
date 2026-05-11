namespace ProjectManagementApi.Models
{
    public class JwtSettings
    {
        public string SecretKey { get; set; } = "YOUR_SECRET_KEY_SHOULD_BE_LONG_AND_RANDOM";
        public int ExpiryMinutes { get; set; } = 60;
    }
}
