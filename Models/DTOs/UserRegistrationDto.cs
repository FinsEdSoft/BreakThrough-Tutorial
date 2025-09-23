using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace BreakThroughAPI.Models.DTOs
{
    /// <summary>
    /// Data transfer object for user registration
    /// </summary>
    public class UserRegistrationDto
    {
        /// <summary>
        /// User's full name
        /// </summary>
        /// <example>John Doe</example>
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        [Description("User's full name (2-100 characters)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// User's email address
        /// </summary>
        /// <example>john.doe@example.com</example>
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [Description("Valid email address")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// User's password
        /// </summary>
        /// <example>MySecurePassword123!</example>
        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
        [Description("Password (minimum 6 characters)")]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// User's gender
        /// </summary>
        /// <example>male</example>
        [Required(ErrorMessage = "Gender is required")]
        [RegularExpression("^(male|female|other)$", ErrorMessage = "Gender must be 'male', 'female', or 'other'")]
        [Description("Gender: male, female, or other")]
        public string Gender { get; set; } = string.Empty;

        /// <summary>
        /// User's timezone
        /// </summary>
        /// <example>UTC</example>
        [Required(ErrorMessage = "Timezone is required")]
        [Description("User's timezone")]
        public string Timezone { get; set; } = string.Empty;
    }
}