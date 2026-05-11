using Microsoft.AspNetCore.Mvc;
using FirebaseAdmin.Auth;
using ProjectManagementApi.Services;

namespace ProjectManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly FirestoreService _firestoreService;

        public AuthController(FirestoreService firestoreService)
        {
            _firestoreService = firestoreService;
        }

        // ----------------------
        // Register
        // ----------------------
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                // Create user in Firebase Auth
                var userRecordArgs = new UserRecordArgs
                {
                    Email = request.Email,
                    Password = request.Password,
                    DisplayName = request.Name
                };

                var userRecord = await FirebaseAuth.DefaultInstance.CreateUserAsync(userRecordArgs);

                // Store additional profile info in Firestore (optional)
                await _firestoreService.CreateUserProfile(userRecord.Uid, request.Name);

                return Ok(new
                {
                    uid = userRecord.Uid,
                    email = userRecord.Email,
                    message = "User registered successfully."
                });
            }
            catch (FirebaseAuthException e)
            {
                return BadRequest(new { error = e.Message });
            }
        }

        // ----------------------
        // Login (client-side)
        // ----------------------
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // With Firebase, email/password login is done client-side using Firebase SDK.
            // Server-side login is not recommended; clients should send the Firebase ID token.
            return BadRequest(new
            {
                message = "Server-side login with email/password is not supported. Use Firebase client SDK."
            });
        }

        // ----------------------
        // Verify Firebase ID Token
        // ----------------------
        [HttpPost("verify-token")]
        public async Task<IActionResult> VerifyToken([FromBody] TokenRequest request)
        {
            try
            {
                // Verify the Firebase ID token
                var decodedToken = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(request.IdToken);
                string uid = decodedToken.Uid;

                // Optionally fetch user profile from Firestore
                var profile = await _firestoreService.GetUserProfile(uid);

                return Ok(new
                {
                    uid,
                    profile
                });
            }
            catch (FirebaseAuthException e)
            {
                return Unauthorized(new { error = e.Message });
            }
        }
    }

    // ----------------------
    // Request Models
    // ----------------------
    public class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class TokenRequest
    {
        public string IdToken { get; set; } = string.Empty;
    }
}
