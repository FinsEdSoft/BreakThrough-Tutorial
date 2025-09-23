using BreakThroughAPI.Models.DTOs;
using BreakThroughAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BreakThroughAPI.Controllers
{
    /// <summary>
    /// Controller for user management operations including registration and authentication
    /// </summary>
    [ApiController]
    [Route("api/[controller]")] // Route: api/users
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Register a new user in the system (No authentication required)
        /// </summary>
        /// <param name="registrationDto">User registration details including name, email, password, gender, and timezone</param>
        /// <returns>Returns the registered user information with success message</returns>
        /// <response code="201">User successfully registered</response>
        /// <response code="400">Invalid input data or email already exists</response>
        /// <response code="500">Internal server error</response>
        [HttpPost("register")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserResponseDto>> RegisterUser([FromBody] UserRegistrationDto registrationDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userService.RegisterUserAsync(registrationDto);
            return CreatedAtAction(nameof(GetUserById), new { userId = result.Id }, result);
        }

        /// <summary>
        /// Authenticate user and generate JWT access token (No authentication required)
        /// </summary>
        /// <param name="loginDto">User login credentials (email and password)</param>
        /// <returns>Returns JWT token and user information for successful authentication</returns>
        /// <response code="200">Login successful, returns JWT token and user info</response>
        /// <response code="400">Invalid credentials or malformed request</response>
        /// <response code="500">Internal server error</response>
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userService.LoginAsync(loginDto);
            return Ok(result);
        }

        /// <summary>
        /// Get user by ID
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>User information</returns>
        [HttpGet("{userId}")]
        public async Task<ActionResult<UserResponseDto>> GetUserById(string userId)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            
            if (user == null)
            {
                return NotFound($"User with ID '{userId}' not found.");
            }

            var userResponse = new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Gender = user.Gender,
                Timezone = user.Timezone,
                CreatedAt = user.CreatedAt,
                Message = "User found successfully"
            };

            return Ok(userResponse);
        }

        /// <summary>
        /// Check if email exists
        /// </summary>
        /// <param name="email">Email to check</param>
        /// <returns>Boolean indicating if email exists</returns>
        [HttpGet("check-email/{email}")]
        [AllowAnonymous]
        public async Task<ActionResult<bool>> CheckEmailExists(string email)
        {
            var exists = await _userService.EmailExistsAsync(email);
            return Ok(new { email, exists });
        }
    }
}