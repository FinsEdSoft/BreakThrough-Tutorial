using BreakThroughAPI.Models;
using BreakThroughAPI.Models.DTOs;
using BreakThroughAPI.Configuration;
using BreakThroughAPI.Exceptions;
using MongoDB.Driver;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace BreakThroughAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IMongoCollection<User> _users;
        private readonly IJwtService _jwtService;

        public UserService(IOptions<MongoDbSettings> mongoSettings, IJwtService jwtService)
        {
            var client = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoSettings.Value.DatabaseName);
            _users = database.GetCollection<User>("users");
            _jwtService = jwtService;
        }

        public async Task<UserResponseDto> RegisterUserAsync(UserRegistrationDto registrationDto)
        {
            // Check if email already exists
            if (await EmailExistsAsync(registrationDto.Email))
            {
                throw new BadRequestException($"User with email '{registrationDto.Email}' already exists.");
            }

            // Hash the password
            var passwordHash = HashPassword(registrationDto.Password);

            // Create new user
            var user = new User
            {
                Name = registrationDto.Name.Trim(),
                Email = registrationDto.Email.Trim().ToLowerInvariant(),
                Gender = registrationDto.Gender.ToLowerInvariant(),
                Timezone = registrationDto.Timezone.Trim(),
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow,
                UserMessages = new List<UserMessage>()
            };

            // Insert user into database
            await _users.InsertOneAsync(user);

            // Return response DTO
            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Gender = user.Gender,
                Timezone = user.Timezone,
                CreatedAt = user.CreatedAt,
                Message = "User registered successfully"
            };
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            // Find user by email
            var user = await GetUserByEmailAsync(loginDto.Email);
            if (user == null)
            {
                throw new BadRequestException("Invalid email or password.");
            }

            // Verify password
            if (!VerifyPassword(loginDto.Password, user.PasswordHash))
            {
                throw new BadRequestException("Invalid email or password.");
            }

            // Generate JWT token
            var token = _jwtService.GenerateToken(user);
            var expiresAt = _jwtService.GetTokenExpiration();

            // Create response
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

            return new LoginResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = userResponse
            };
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            return await _users.Find(u => u.Email == email.ToLowerInvariant()).FirstOrDefaultAsync();
        }

        public async Task<User?> GetUserByIdAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return null;

            return await _users.Find(u => u.Id == userId).FirstOrDefaultAsync();
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var count = await _users.CountDocumentsAsync(u => u.Email == email.ToLowerInvariant());
            return count > 0;
        }

        public bool VerifyPassword(string password, string hash)
        {
            var hashedPassword = HashPassword(password);
            return hashedPassword == hash;
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}