using hotel.Models;

namespace hotel.Services
{
    public interface IAuthService
    {
        LoginResult Login(string login, string password);
    }
}
