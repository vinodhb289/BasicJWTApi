namespace BasicAuthApi
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime Expires { get; set; }
        public bool IsRevoked { get; set; }
        public string UserId { get; set; } = string.Empty;
    }

    public record RefreshRequest(string RefreshToken);
    public record AuthResponse(string AccessToken, string RefreshToken);
}
