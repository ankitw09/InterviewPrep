namespace InterviewAPI.Infrastructure.Settings
{
    /// <summary>
    /// JWT (JSON Web Token) Settings - configuration class for JWT authentication
    /// 
    /// INTERVIEW NOTES - Configuration Pattern:
    /// - Maps to appsettings.json "JwtSettings" section
    /// - Strongly-typed configuration (type-safe access)
    /// - Bound using IOptions<JwtSettings> pattern
    /// - Alternative to accessing IConfiguration directly with strings
    /// 
    /// INTERVIEW NOTES - IOptions Pattern Benefits:
    /// - Type safety: Compile-time checking
    /// - IntelliSense support
    /// - Validation: Can add data annotations
    /// - Testability: Easy to mock
    /// - Reusability: Inject anywhere needed
    /// 
    /// INTERVIEW NOTES - appsettings.json Example:
    /// {
    ///   "JwtSettings": {
    ///     "SecretKey": "your-256-bit-secret-key-here",
    ///     "Issuer": "InterviewAPI",
    ///     "Audience": "InterviewAPIClients",
    ///     "ExpirationMinutes": 1440
    ///   }
    /// }
    /// </summary>
    public class JwtSettings
    {
        /// <summary>
        /// Secret key for signing JWT tokens
        /// 
        /// INTERVIEW NOTES - Secret Key:
        /// - Used to sign and verify JWT tokens
        /// - Must be kept secret (never commit to source control)
        /// - Should be at least 256 bits (32 characters) for HS256 algorithm
        /// - In production: Use Azure Key Vault, AWS Secrets Manager, or environment variables
        /// - Same key used for signing and verification (symmetric encryption)
        /// </summary>
        public string SecretKey { get; set; } = string.Empty;

        /// <summary>
        /// Token issuer (who creates the token)
        /// 
        /// INTERVIEW NOTES - Issuer (iss claim):
        /// - Identifies who issued the token
        /// - Usually your application name or URL
        /// - Validated on token verification
        /// - Prevents tokens from other systems being used
        /// - Example: "https://myapi.com" or "MyCompanyAPI"
        /// </summary>
        public string Issuer { get; set; } = string.Empty;

        /// <summary>
        /// Token audience (who can use the token)
        /// 
        /// INTERVIEW NOTES - Audience (aud claim):
        /// - Identifies intended recipients
        /// - Can be a URL, application name, or identifier
        /// - Validated on token verification
        /// - Prevents tokens meant for other apps being used
        /// - Multiple audiences possible (comma-separated or array)
        /// - Example: "https://myapi.com", "mobile-app", "web-app"
        /// </summary>
        public string Audience { get; set; } = string.Empty;

        /// <summary>
        /// Token expiration time in minutes
        /// 
        /// INTERVIEW NOTES - Expiration:
        /// - How long token remains valid
        /// - Shorter = more secure but worse UX (frequent re-login)
        /// - Longer = better UX but higher security risk if compromised
        /// - Common values:
        ///   - Short-lived: 15-60 minutes (with refresh tokens)
        ///   - Medium: 8-24 hours (typical for web apps)
        ///   - Long: 7-30 days (mobile apps, remember me)
        /// - Best practice: Short access token + long refresh token
        /// - Stored in "exp" claim (Unix timestamp)
        /// </summary>
        public int ExpirationMinutes { get; set; } = 1440; // Default: 24 hours
    }
}
