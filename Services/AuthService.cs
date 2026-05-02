using SmartExpenseTracker.Data;
using SmartExpenseTracker.Helpers;
using SmartExpenseTracker.Models;

namespace SmartExpenseTracker.Services
{
    public class AuthService
    {
        private readonly UserRepository _repo = new UserRepository();

        public bool Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            User user = _repo.GetByCredentials(username, password);
            if (user == null) return false;

            UserSession.Login(user);
            return true;
        }

        public (bool Success, string Error) Register(string username, string password, string fullName)
        {
            if (string.IsNullOrWhiteSpace(username))
                return (false, "Username is required.");
            if (username.Length < 4)
                return (false, "Username must be at least 4 characters.");
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                return (false, "Password must be at least 6 characters.");
            if (string.IsNullOrWhiteSpace(fullName))
                return (false, "Full name is required.");
            if (_repo.UsernameExists(username))
                return (false, "Username already taken.");

            bool success = _repo.Register(username, password, fullName);
            return success ? (true, null) : (false, "Registration failed. Try again.");
        }

        public void Logout()
        {
            UserSession.Logout();
        }
    }
}
