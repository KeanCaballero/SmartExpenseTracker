namespace SmartExpenseTracker.Helpers
{
    public static class UserSession
    {
        public static int UserId { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }
        public static bool IsAdmin => Role == "Admin";

        public static void Login(Models.User user)
        {
            UserId = user.UserId;
            Username = user.Username;
            FullName = user.FullName;
            Role = user.Role;
        }

        public static void Logout()
        {
            UserId = 0;
            Username = FullName = Role = null;
        }
    }
}
