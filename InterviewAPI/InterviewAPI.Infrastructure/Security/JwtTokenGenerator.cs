using InterviewAPI.Core.DTOs;
using InterviewAPI.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace InterviewAPI.Infrastructure.Security
{
    /// <summary>
    /// JWT Token Generator - creates JSON Web Tokens for authenticated users
    /// 
    /// INTERVIEW NOTES - JWT (JSON Web Token):
    /// - Compact, URL-safe token format
    /// - Self-contained: Contains all user info (claims)
    /// - Stateless: Server doesn't store session data
    /// - Structure: Header.Payload.Signature (Base64 encoded)
    /// - Header: Algorithm + token type
    /// - Payload: Claims (user data)
    /// - Signature: Verifies token hasn't been tampered with
    /// 
    /// INTERVIEW NOTES - JWT vs Session Cookies:
    /// JWT:
    /// - Stateless (no server-side storage)
    /// - Scales horizontally (no session affinity)
    /// - Works across domains
    /// - Can't invalidate before expiration
    /// - Larger payload
    /// 
    /// Session Cookies:
    /// - Stateful (server stores session)
    /// - Easy to invalidate
    /// - Smaller payload
    /// - Requires session affinity or shared session store
    /// </summary>
    public class JwtTokenGenerator
    {
        private readonly JwtSettings _jwtSettings;

        /// <summary>
        /// Constructor with JWT settings injection
        /// 
        /// INTERVIEW NOTES - IOptions Pattern:
        /// - IOptions<JwtSettings> injects configuration
        /// - .Value property accesses the settings object
        /// - Allows configuration changes without code changes
        /// - Reads from appsettings.json
        /// </summary>
        public JwtTokenGenerator(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value ?? throw new ArgumentNullException(nameof(jwtSettings));
        }

        /// <summary>
        /// Generates a JWT token for an authenticated user
        /// 
        /// INTERVIEW NOTES - Token Generation Flow:
        /// 1. Create claims (user data)
        /// 2. Create signing credentials (secret key)
        /// 3. Create token descriptor (claims + expiration + signing)
        /// 4. Generate token string
        /// 5. Return token to client
        /// 
        /// INTERVIEW NOTES - Claims-Based Authentication:
        /// - Claims are statements about the user (name, email, role, etc.)
        /// - Embedded in token payload
        /// - Client sends entire token with each request
        /// - Server validates signature and reads claims
        /// - No database lookup needed for every request
        /// </summary>
        public string GenerateToken(UserResponseDto user)
        {
            // Create claims (token payload)
            // INTERVIEW NOTES - Standard JWT Claims:
            // - sub (subject): User identifier (unique ID)
            // - email: User's email address
            // - name: User's full name
            // - Custom claims can be added
            // - Claims available in [Authorize] endpoints via User.Claims
            var claims = new List<Claim>
            {
                // Subject claim - unique user identifier
                // Available in controller via User.FindFirst(ClaimTypes.NameIdentifier)
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                
                // Email claim
                // Available via User.FindFirst(ClaimTypes.Email)
                new Claim(ClaimTypes.Email, user.Email),
                
                // Name claim (combined first + last)
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                
                // Given name (first name)
                new Claim(ClaimTypes.GivenName, user.FirstName),
                
                // Surname (last name)
                new Claim(ClaimTypes.Surname, user.LastName),

                // JWT standard claim (jti - JWT ID, unique identifier for this token)
                // Useful for token revocation tracking
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

                // Additional custom claims can be added:
                // new Claim("country", user.Country),
                // new Claim("profession", user.Profession),
                // new Claim(ClaimTypes.Role, "User"), // For role-based authorization
            };

            // Create signing credentials
            // INTERVIEW NOTES - Signing Credentials:
            // - Secret key converted to byte array
            // - SymmetricSecurityKey: Same key for signing and verification
            // - HmacSha256: HMAC using SHA-256 hash algorithm
            // - Server verifies signature to ensure token not tampered with
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Calculate expiration time
            // INTERVIEW NOTES - Token Expiration:
            // - UtcNow + configured minutes
            // - Always use UTC to avoid timezone issues
            // - Stored in "exp" claim (Unix timestamp)
            // - Token rejected after expiration
            var expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

            // Create the token
            // INTERVIEW NOTES - SecurityTokenDescriptor:
            // - Subject: ClaimsIdentity containing all claims
            // - Expires: When token becomes invalid
            // - Issuer: Who created the token
            // - Audience: Who can use the token
            // - SigningCredentials: How to sign the token
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expiration,
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                SigningCredentials = credentials
            };

            // Generate the token string
            // INTERVIEW NOTES - JwtSecurityTokenHandler:
            // - Creates the actual JWT token
            // - Serializes to string format: Header.Payload.Signature
            // - Each part is Base64-encoded
            // - Can be decoded at jwt.io for inspection (without secret key)
            // - Signature requires secret key to verify or recreate
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            // Return the token string
            // INTERVIEW NOTES - Using the Token:
            // - Client stores token (localStorage, sessionStorage, memory)
            // - Client sends in Authorization header: "Bearer {token}"
            // - Server validates signature and expiration
            // - Server reads claims without database lookup
            return tokenString;
        }

        /// <summary>
        /// Validates a JWT token (optional utility method)
        /// 
        /// INTERVIEW NOTES - Token Validation:
        /// - Usually handled by [Authorize] attribute automatically
        /// - This method shows what happens behind the scenes
        /// - Validates: signature, expiration, issuer, audience
        /// - Returns claims principal if valid
        /// </summary>
        public ClaimsPrincipal? ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtSettings.SecretKey);

            try
            {
                // Token validation parameters
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = _jwtSettings.Audience,
                    ValidateLifetime = true, // Check expiration
                    ClockSkew = TimeSpan.Zero // No tolerance for expiration
                };

                // Validate and return claims
                var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
                return principal;
            }
            catch
            {
                // Token validation failed
                return null;
            }
        }
    }
}
