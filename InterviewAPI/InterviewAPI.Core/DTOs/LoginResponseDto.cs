namespace InterviewAPI.Core.DTOs
{
    /// <summary>
    /// Data Transfer Object for login response
    /// 
    /// INTERVIEW NOTES:
    /// - Returned after successful login
    /// - Contains JWT token for subsequent authenticated requests
    /// - May include user info to avoid additional API call
    /// </summary>
    public class LoginResponseDto
    {
        /// <summary>
        /// JWT (JSON Web Token) for authentication
        /// 
        /// INTERVIEW NOTES - JWT Token:
        /// - Self-contained token with user claims (id, email, roles, etc.)
        /// - Stateless: server doesn't store session, just validates signature
        /// - Format: Header.Payload.Signature (Base64 encoded)
        /// - Client sends this in Authorization header: "Bearer {token}"
        /// - Token has expiration time (e.g., 24 hours)
        /// - Can be decoded at jwt.io to inspect claims (for debugging)
        /// </summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Token expiration date/time
        /// 
        /// INTERVIEW NOTES:
        /// - Tells client when token expires
        /// - Client can refresh token before expiration
        /// - Using UTC to avoid timezone issues
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// User information (optional, saves a round-trip)
        /// 
        /// INTERVIEW NOTES:
        /// - Including user data avoids client making another API call
        /// - Reduces round trips and improves UX
        /// - Trade-off: slightly larger response size
        /// </summary>
        public UserResponseDto? User { get; set; }
    }
}
