namespace BreakThroughAPI.Exceptions
{
    public class UserNotFoundException : Exception
    {
        public string UserId { get; }

        public UserNotFoundException(string userId) 
            : base($"User with ID '{userId}' was not found.")
        {
            UserId = userId;
        }

        public UserNotFoundException(string userId, string message) 
            : base(message)
        {
            UserId = userId;
        }

        public UserNotFoundException(string userId, string message, Exception innerException) 
            : base(message, innerException)
        {
            UserId = userId;
        }
    }

    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message)
        {
        }

        public BadRequestException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}