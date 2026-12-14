namespace LanguageLearningAI.API.Auth
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        /// <summary>
        /// HMAC signing key. Must be provided via user-secrets or environment variables, never appsettings.json.
        /// </summary>
        public string Key { get; set; } = string.Empty;

        public int ExpiryMinutes { get; set; } = 60;
    }
}
