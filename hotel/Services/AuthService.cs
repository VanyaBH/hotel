using System;
using System.Security.Cryptography;
using System.Text;
using hotel.Models;
using hotel.Repositories;

namespace hotel.Services
{
    /// <summary>
    /// Проверяет логин, активность пользователя и пароль.
    /// Поддерживает BCrypt и, для совместимости со старыми данными, SHA-256 в hex.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly UserRepository _userRepository;

        public AuthService(UserRepository userRepository)
        {
            if (userRepository == null)
            {
                throw new ArgumentNullException("userRepository");
            }

            _userRepository = userRepository;
        }

        public LoginResult Login(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login))
            {
                return LoginResult.Fail("Введите логин.");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                return LoginResult.Fail("Введите пароль.");
            }

            UserAccount user = _userRepository.GetByLogin(login.Trim());

            if (user == null)
            {
                return LoginResult.Fail("Пользователь с таким логином не найден.");
            }

            if (!user.IsActive)
            {
                return LoginResult.Fail("Учетная запись отключена.");
            }

            if (!VerifyPassword(password, user.PasswordHash))
            {
                return LoginResult.Fail("Неверный пароль.");
            }

            if (user.Role == UserRole.Unknown)
            {
                return LoginResult.Fail("Для пользователя указана неизвестная роль. Проверьте таблицу roles.");
            }

            return LoginResult.Success(user);
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            if (storedHash.StartsWith("$2"))
            {
                return BCrypt.Net.BCrypt.Verify(password, storedHash);
            }

            string sha256 = ComputeSha256(password);
            return string.Equals(sha256, storedHash, StringComparison.OrdinalIgnoreCase);
        }

        private static string ComputeSha256(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input ?? string.Empty));
                StringBuilder sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
