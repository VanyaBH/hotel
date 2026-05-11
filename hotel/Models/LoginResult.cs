namespace hotel.Models
{
    public class LoginResult
    {
        public bool IsSuccess { get; private set; }

        public string Message { get; private set; }

        // Оставлено для совместимости с кодом формы.
        public string ErrorMessage => Message;

        public UserAccount User { get; private set; }

        public static LoginResult Success(UserAccount user)
        {
            return new LoginResult
            {
                IsSuccess = true,
                Message = string.Empty,
                User = user
            };
        }

        public static LoginResult Fail(string message)
        {
            return new LoginResult
            {
                IsSuccess = false,
                Message = message,
                User = null
            };
        }
    }
}
